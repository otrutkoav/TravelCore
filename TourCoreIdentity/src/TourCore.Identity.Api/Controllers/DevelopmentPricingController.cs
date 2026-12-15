using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OpenIddict.Abstractions;
using Account = TourCore.Identity.Infrastructure.Persistence.IdentityUser;

namespace TourCore.Identity.Api.Controllers;

// Temporary adapter for the development Pricing API until it accepts Authority.
[ApiController]
[Authorize(Policy = ManagementAuthorization.SelfService)]
[EnableRateLimiting("identity-login")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DevelopmentPricingController(IHostEnvironment environment, UserManager<Account> users) : ControllerBase
{
    [HttpPost("api/v1/auth/development/pricing")]
    public async Task<IActionResult> Pricing()
    {
        if (!environment.IsDevelopment() || HttpContext.RequestServices.GetService<IAccessTokenIssuer>() is not { } issuer)
            return NotFound();

        if (!User.HasAudience("TourCore.Admin.Api") || !User.HasScope("tourcore.admin"))
            return Forbid(OpenIddict.Validation.AspNetCore.OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

        var user = await users.FindByIdAsync(User.GetClaim(OpenIddictConstants.Claims.Subject)!);
        if (user is not { IsActive: true } || await users.IsLockedOutAsync(user))
            return Unauthorized();

        return Ok(issuer.IssuePricing(user.UserName!, (await users.GetRolesAsync(user)).ToArray()));
    }
}
