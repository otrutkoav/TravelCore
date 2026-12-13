using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OpenIddict.Abstractions;
using TourCore.Identity.Application;
using TourCore.Identity.Contracts;
using TourCore.Identity.Infrastructure.Persistence;
using TourCore.Shared.Pagination;
using Account = TourCore.Identity.Infrastructure.Persistence.IdentityUser;

namespace TourCore.Identity.Infrastructure;

public sealed class AccountStore(
    IdentityDbContext db,
    UserManager<Account> users,
    IdentityLogin audit,
    IOpenIddictTokenManager tokens) : IAccountStore
{
    public Task<bool> IsAdministratorAsync(string id, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        return WithRole(db.Users, AccountAdministration.Administrator)
            .AnyAsync(user => user.Id == id && user.IsActive &&
                (!user.LockoutEnabled || user.LockoutEnd == null || user.LockoutEnd <= now), cancellationToken);
    }

    public Task<string[]> RolesAsync(CancellationToken cancellationToken)
    {
        return db.Roles.OrderBy(role => role.Name).Select(role => role.Name!).ToArrayAsync(cancellationToken);
    }

    public async Task<PagedResponse<AccountDto>> ListAsync(
        AccountQuery query,
        PagedRequest page,
        CancellationToken cancellationToken)
    {
        var source = db.Users.AsNoTracking();
        if (query.IsActive.HasValue)
            source = source.Where(user => user.IsActive == query.IsActive.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToUpperInvariant();
            source = source.Where(user => user.NormalizedUserName!.Contains(term) || user.NormalizedEmail!.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
            source = WithRole(source, query.Role);

        var count = await source.CountAsync(cancellationToken);
        var items = await Project(source.OrderBy(user => user.NormalizedUserName)
            .ThenBy(user => user.Id).Skip(page.Skip).Take(page.PageSize)).ToArrayAsync(cancellationToken);
        return new PagedResponse<AccountDto>(items, page.PageNumber, page.PageSize, count);
    }

    public Task<AccountDto?> FindAsync(string id, CancellationToken cancellationToken)
    {
        return Project(db.Users.AsNoTracking().Where(user => user.Id == id)).SingleOrDefaultAsync(cancellationToken);
    }

    public Task<AccountDto> CreateAsync(string actor, CreateAccount request, CancellationToken cancellationToken)
    {
        return WriteAsync(actor, "account_created", async () =>
        {
            var account = new Account
            {
                UserName = request.Username.Trim(),
                Email = request.Email.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };
            Ensure(await users.CreateAsync(account, request.Password));
            if (request.Roles.Length > 0)
                Ensure(await users.AddToRolesAsync(account, request.Roles));

            return account.Id;
        }, cancellationToken);
    }

    public Task<AccountDto> UpdateAsync(string actor, string id, UpdateAccess request, CancellationToken cancellationToken)
    {
        return WriteAsync(actor, "access_updated", async () =>
        {
            var account = await db.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken)
                ?? throw AccountAdministration.Missing();
            if (account.ConcurrencyStamp != request.Version)
                throw Conflict();

            var current = await users.GetRolesAsync(account);
            var remove = current.Except(request.Roles).ToArray();
            var add = request.Roles.Except(current).ToArray();
            if (remove.Length > 0)
                Ensure(await users.RemoveFromRolesAsync(account, remove));
            if (add.Length > 0)
                Ensure(await users.AddToRolesAsync(account, add));

            account.IsActive = request.IsActive;
            if (request.Unlock)
            {
                account.LockoutEnd = null;
                account.AccessFailedCount = 0;
            }

            Ensure(await users.UpdateSecurityStampAsync(account));
            await tokens.RevokeBySubjectAsync(id, cancellationToken);
            return id;
        }, cancellationToken);
    }

    private IQueryable<Account> WithRole(IQueryable<Account> source, string name)
    {
        return source.Where(user => db.UserRoles.Any(link => link.UserId == user.Id &&
            db.Roles.Any(role => role.Id == link.RoleId && role.Name == name)));
    }

    private IQueryable<AccountDto> Project(IQueryable<Account> source)
    {
        return source.Select(user => new AccountDto(
            user.Id, user.UserName!, user.Email!, user.IsActive, user.LockoutEnd,
            user.CreatedAtUtc, user.LastLoginAtUtc,
            (from link in db.UserRoles
             join role in db.Roles on link.RoleId equals role.Id
             where link.UserId == user.Id
             orderby role.Name
             select role.Name!).ToArray(),
            user.ConcurrencyStamp!));
    }

    private async Task<AccountDto> WriteAsync(
        string actor,
        string eventType,
        Func<Task<string>> write,
        CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        // Serialize access changes before rechecking the actor to prevent mutual administrator lockout.
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"""SELECT 1 FROM "AspNetRoles" WHERE "Name" = {AccountAdministration.Administrator} FOR UPDATE""",
            cancellationToken);
        if (!await IsAdministratorAsync(actor, cancellationToken))
            throw new AccountException(AccountFailure.Forbidden, "access_denied", "Недостаточно прав.");

        try
        {
            var id = await write();
            await audit.AuditAsync(eventType, id, null, true, actor);
            var result = await FindAsync(id, cancellationToken) ?? throw AccountAdministration.Missing();
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw Conflict();
        }
    }

    private static void Ensure(IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var codes = result.Errors.Select(error => error.Code).ToArray();
        if (codes.Contains("ConcurrencyFailure"))
            throw Conflict();

        if (codes.Any(code => code is "DuplicateEmail" or "DuplicateUserName"))
            throw new AccountException(AccountFailure.Conflict, "duplicate_user", "Имя или адрес уже занят.", codes);

        throw new AccountException(AccountFailure.Invalid, "invalid_user", "Проверьте данные пользователя и пароль.", codes);
    }

    private static AccountException Conflict()
    {
        return new AccountException(AccountFailure.Conflict, "user_conflict", "Данные изменились. Обновите список.");
    }
}
