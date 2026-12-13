using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OpenIddict.Abstractions;
using TourCore.Identity.Application;
using TourCore.Identity.Contracts;

namespace TourCore.Identity.Api.Controllers;

[ApiController]
[Route("api/v1")]
[EnableRateLimiting("identity-login")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PasswordsController(IPasswordService passwords) : ControllerBase
{
    /// <summary>Сменить собственный пароль и завершить сеансы.</summary>
    [Authorize(Policy = ManagementAuthorization.SelfService)]
    [HttpPost("auth/password/change")]
    public async Task<IActionResult> Change(ChangePassword request, CancellationToken cancellationToken)
    {
        await passwords.ChangeAsync(User.GetClaim(OpenIddictConstants.Claims.Subject)!, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Подтвердить пароль администратора и получить код восстановления другого пользователя.</summary>
    [Authorize(Policy = ManagementAuthorization.Policy)]
    [HttpPost("users/{id}/password-reset")]
    public Task<RecoveryCode> Issue(string id, ConfirmPassword request, CancellationToken cancellationToken)
    {
        return passwords.IssueAsync(User.GetClaim(OpenIddictConstants.Claims.Subject)!, id, request.CurrentPassword, cancellationToken);
    }

    /// <summary>Установить новый пароль по одноразовому коду.</summary>
    [AllowAnonymous]
    [HttpPost("auth/password/reset")]
    public async Task<IActionResult> Reset(ResetPassword request, CancellationToken cancellationToken)
    {
        await passwords.ResetAsync(request, cancellationToken);
        return NoContent();
    }
}
