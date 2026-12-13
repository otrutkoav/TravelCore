using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using TourCore.Identity.Application;
using TourCore.Identity.Contracts;
using TourCore.Identity.Infrastructure.Persistence;
using Account = TourCore.Identity.Infrastructure.Persistence.IdentityUser;

namespace TourCore.Identity.Infrastructure;

public sealed class PasswordService(
    IdentityDbContext database,
    UserManager<Account> users,
    SignInManager<Account> signIn,
    IOpenIddictTokenManager tokens,
    IdentityLogin audit) : IPasswordService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private async Task<Account> ConfirmAsync(string subject, string password, CancellationToken cancellationToken)
    {
        var user = await database.Users.SingleOrDefaultAsync(item => item.Id == subject, cancellationToken);
        if (user is not { IsActive: true })
            throw new AccountException(AccountFailure.Forbidden, "access_denied", "Недостаточно прав.");

        var check = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (!check.Succeeded)
        {
            await audit.AuditAsync(check.IsLockedOut ? "lockout" : "password_confirmation_failed", subject, null, false, subject);
            throw new AccountException(AccountFailure.Invalid, "invalid_credentials", "Не удалось подтвердить текущий пароль.");
        }

        return user;
    }

    public async Task ChangeAsync(string subject, ChangePassword request, CancellationToken cancellationToken)
    {
        var user = await ConfirmAsync(subject, request.CurrentPassword, cancellationToken);
        if (request.CurrentPassword == request.NewPassword)
            throw new AccountException(AccountFailure.Invalid, "unchanged_password", "Выберите другой пароль.");

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        EnsurePassword(await users.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword));
        await tokens.RevokeBySubjectAsync(subject, cancellationToken);
        await audit.AuditAsync("password_changed", subject, null, true, subject);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<RecoveryCode> IssueAsync(
        string actor, string id, string currentPassword, CancellationToken cancellationToken)
    {
        if (actor == id)
            throw new AccountException(AccountFailure.Conflict, "self_reset", "Используйте смену пароля.");

        var administrator = await ConfirmAsync(actor, currentPassword, cancellationToken);
        if (!await users.IsInRoleAsync(administrator, AccountAdministration.Administrator))
            throw new AccountException(AccountFailure.Forbidden, "access_denied", "Недостаточно прав.");

        var user = await database.Users.SingleOrDefaultAsync(item => item.Id == id && item.IsActive, cancellationToken)
            ?? throw AccountAdministration.Missing();
        var code = await users.GeneratePasswordResetTokenAsync(user);
        await audit.AuditAsync("password_reset_issued", id, null, true, actor);
        return new RecoveryCode { Code = code, ExpiresInSeconds = (int)Lifetime.TotalSeconds };
    }

    public async Task ResetAsync(ResetPassword request, CancellationToken cancellationToken)
    {
        var user = await users.FindByNameAsync(request.Username);
        if (user is not { IsActive: true } ||
            !await users.VerifyUserTokenAsync(user, users.Options.Tokens.PasswordResetTokenProvider,
                UserManager<Account>.ResetPasswordTokenPurpose, request.Code))
        {
            await audit.AuditAsync("password_reset_failed", user?.Id, null, false);
            throw new AccountException(AccountFailure.Invalid, "invalid_reset_code", "Код недействителен или истёк.");
        }

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        EnsurePassword(await users.ResetPasswordAsync(user, request.Code, request.NewPassword));
        await tokens.RevokeBySubjectAsync(user.Id, cancellationToken);
        await audit.AuditAsync("password_reset", user.Id, null, true);
        await transaction.CommitAsync(cancellationToken);
    }

    private static void EnsurePassword(IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var codes = result.Errors.Select(error => error.Code).ToArray();
        if (codes.Contains("ConcurrencyFailure"))
            throw new AccountException(AccountFailure.Conflict, "user_conflict", "Данные изменились. Повторите вход.");

        throw new AccountException(AccountFailure.Invalid, "invalid_password", "Проверьте требования к паролю.", codes);
    }
}
