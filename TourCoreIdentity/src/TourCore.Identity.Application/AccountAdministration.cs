using TourCore.Identity.Contracts;
using TourCore.Shared.Pagination;

namespace TourCore.Identity.Application;

public interface IAccountStore
{
    Task<bool> IsAdministratorAsync(string id, CancellationToken cancellationToken);
    Task<string[]> RolesAsync(CancellationToken cancellationToken);
    Task<PagedResponse<AccountDto>> ListAsync(AccountQuery query, PagedRequest page, CancellationToken cancellationToken);
    Task<AccountDto?> FindAsync(string id, CancellationToken cancellationToken);
    Task<AccountDto> CreateAsync(string actor, CreateAccount request, CancellationToken cancellationToken);
    Task<AccountDto> UpdateAsync(string actor, string id, UpdateAccess request, CancellationToken cancellationToken);
}

public enum AccountFailure
{
    Invalid,
    Forbidden,
    Missing,
    Conflict
}

public sealed class AccountException(AccountFailure failure, string code, string message, string[]? details = null)
    : Exception(message)
{
    public AccountFailure Failure { get; } = failure;
    public string Code { get; } = code;
    public string[]? Details { get; } = details;
}

public sealed class AccountAdministration(IAccountStore store)
{
    public const string Administrator = "IdentityAdmin";

    public Task<string[]> RolesAsync(CancellationToken cancellationToken)
    {
        return store.RolesAsync(cancellationToken);
    }

    public Task<PagedResponse<AccountDto>> ListAsync(AccountQuery query, CancellationToken cancellationToken)
    {
        return store.ListAsync(query, new PagedRequest(query.PageNumber, query.PageSize), cancellationToken);
    }

    public async Task<AccountDto> GetAsync(string id, CancellationToken cancellationToken)
    {
        return await store.FindAsync(id, cancellationToken) ?? throw Missing();
    }

    public async Task<AccountDto> CreateAsync(string actor, CreateAccount request, CancellationToken cancellationToken)
    {
        await ValidateRolesAsync(request.Roles, cancellationToken);
        return await store.CreateAsync(actor, request, cancellationToken);
    }

    public async Task<AccountDto> UpdateAsync(string actor, string id, UpdateAccess request, CancellationToken cancellationToken)
    {
        if (actor == id)
            throw new AccountException(AccountFailure.Conflict, "self_access_change", "Нельзя менять собственные права и статус.");

        await ValidateRolesAsync(request.Roles, cancellationToken);
        return await store.UpdateAsync(actor, id, request, cancellationToken);
    }

    public static AccountException Missing()
    {
        return new AccountException(AccountFailure.Missing, "user_not_found", "Пользователь не найден.");
    }

    private async Task ValidateRolesAsync(string[] roles, CancellationToken cancellationToken)
    {
        var known = await store.RolesAsync(cancellationToken);
        if (roles.Distinct(StringComparer.Ordinal).Count() != roles.Length ||
            roles.Any(role => !known.Contains(role, StringComparer.Ordinal)))
            throw new AccountException(AccountFailure.Invalid, "invalid_roles", "Роли должны существовать и не повторяться.");
    }
}
