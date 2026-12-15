using TourCore.Identity.Infrastructure;
using Microsoft.AspNetCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using IdentityUser = TourCore.Identity.Infrastructure.Persistence.IdentityUser;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace TourCore.Identity.Api.Controllers;

[ApiController]
[AllowAnonymous]
[EnableRateLimiting("identity-login")]
public sealed class AuthController(
    IdentityLogin login,
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn) : Controller
{
    private const string Scheme = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme;
    private const string Stamp = "account_stamp";

    [HttpPost("api/v1/auth/login")]
    public Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        return CompatibilityAsync(request.Username, request.Password, false);
    }

    [HttpGet("connect/authorize")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> AuthorizeClient()
    {
        var request = HttpContext.GetOpenIddictServerRequest()!;
        var management = request.ClientId == ManagementAuthorization.Client
            && request.HasScope(ManagementAuthorization.Scope);
        if (!management && (request.ClientId is not ("admin-ui" or "admin-swagger") || !request.HasScope("tourcore.admin")))
            return Forbid(Scheme);

        var user = await signIn.ValidateSecurityStampAsync(User);
        if (user is not { IsActive: true } || await users.IsLockedOutAsync(user) || request.HasPromptValue(PromptValues.Login))
        {
            if (request.HasPromptValue(PromptValues.None))
                return Forbid(Scheme);

            var query = Request.Query.Where(pair => !pair.Key.Equals("prompt", StringComparison.OrdinalIgnoreCase));
            ViewData["ReturnUrl"] = "/connect/authorize" + QueryString.Create(query);
            return View("Login");
        }

        return SignIn(await CreatePrincipalAsync(user, request.GetScopes()), Scheme);
    }

    [HttpPost("account/login")]
    [ValidateAntiForgeryToken]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> Submit([FromForm] string username, [FromForm] string password)
    {
        var returnUrl = Request.Form["returnUrl"].ToString();
        if (!Url.IsLocalUrl(returnUrl) || !returnUrl.StartsWith("/connect/authorize?", StringComparison.Ordinal))
            return BadRequest(new OAuthError("invalid_request"));

        ViewData["ReturnUrl"] = returnUrl;
        var user = await login.CheckAsync(username, password);
        if (user is null)
        {
            ViewData["Error"] = "Неверное имя пользователя или пароль.";
            return View("Login");
        }

        await signIn.SignInAsync(user, isPersistent: false);
        return LocalRedirect(returnUrl);
    }

    [HttpGet("connect/logout")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> Logout()
    {
        var request = HttpContext.GetOpenIddictServerRequest()!;
        if (string.IsNullOrEmpty(request.IdTokenHint))
            return BadRequest(new OAuthError("invalid_request"));

        var ticket = await HttpContext.AuthenticateAsync(Scheme);
        if (ticket.Principal is null || !ticket.Principal.HasAudience("admin-ui"))
            return BadRequest(new OAuthError("invalid_request"));

        if (ticket.Principal.GetClaim(Claims.Subject) == users.GetUserId(User))
            await signIn.SignOutAsync();

        return SignOut(new AuthenticationProperties(), Scheme);
    }

    [HttpPost("connect/token")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> Token()
    {
        var request = HttpContext.GetOpenIddictServerRequest()!;
        if (request.IsPasswordGrantType())
            return await CompatibilityAsync(request.Username!, request.Password!, true);

        if (request.IsClientCredentialsGrantType())
        {
            if (request.ClientId != "catalog-reader" || !request.HasScope("tourcore.admin"))
                return Forbid(Scheme);

            return SignIn(Principal(request.ClientId, ["CatalogReader"], request.GetScopes()), Scheme);
        }

        var ticket = await HttpContext.AuthenticateAsync(Scheme);
        var subject = ticket.Principal?.GetClaim(Claims.Subject);
        var user = subject is null ? null : await users.FindByIdAsync(subject);
        if (ticket.Principal is null || user is not { IsActive: true, SecurityStamp: not null } ||
            await users.IsLockedOutAsync(user) || user.SecurityStamp != ticket.Principal.GetClaim(Stamp))
            return Forbid(Scheme);

        var principal = await CreatePrincipalAsync(user, ticket.Principal.GetScopes());
        principal.SetAuthorizationId(ticket.Principal.GetAuthorizationId());
        return SignIn(principal, Scheme);
    }

    private async Task<ClaimsPrincipal> CreatePrincipalAsync(IdentityUser user, IEnumerable<string> scopes)
    {
        var roles = await users.GetRolesAsync(user);
        var resources = new List<string>();
        var granted = new List<string>();
        if (scopes.Contains("tourcore.admin"))
        {
            resources.Add("TourCore.Admin.Api");
            granted.AddRange(roles.Where(role => role.StartsWith("Catalog", StringComparison.Ordinal)));
        }
        if (scopes.Contains(ManagementAuthorization.Scope))
        {
            resources.Add(ManagementAuthorization.Audience);
            granted.AddRange(roles.Where(role => role == TourCore.Identity.Application.AccountAdministration.Administrator));
        }

        var principal = Principal(user.Id, granted, scopes).SetResources(resources).SetClaim(Stamp, user.SecurityStamp);
        ((ClaimsIdentity)principal.Identity!).AddClaim(
            new Claim(Claims.Name, user.UserName!).SetDestinations(Destinations.IdentityToken));
        return principal;
    }

    private static ClaimsPrincipal Principal(string subject, IEnumerable<string> roles, IEnumerable<string> scopes)
    {
        var identity = new ClaimsIdentity(Scheme, Claims.Name, Claims.Role);
        identity.AddClaim(new Claim(Claims.Subject, subject));
        foreach (var role in roles)
            identity.AddClaim(new Claim(Claims.Role, role).SetDestinations(Destinations.AccessToken));

        return new ClaimsPrincipal(identity).SetScopes(scopes).SetResources("TourCore.Admin.Api");
    }

    private async Task<IActionResult> CompatibilityAsync(string name, string password, bool oauth)
    {
        var issuer = HttpContext.RequestServices.GetService<IAccessTokenIssuer>();
        if (issuer is null)
            return NotFound();

        var user = await login.CheckAsync(name, password);
        if (user is null)
        {
            if (oauth)
                return BadRequest(new OAuthError("invalid_grant"));

            return Unauthorized(new IdentityApiErrorResponse(
                "invalid_credentials",
                "Неверное имя пользователя или пароль.",
                null,
                System.Diagnostics.Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier));
        }

        Response.Headers.CacheControl = "no-store";
        var roles = await users.GetRolesAsync(user);
        var token = issuer.Issue(user.UserName!, roles.Where(role =>
            role != TourCore.Identity.Application.AccountAdministration.Administrator).ToArray());
        await login.AuditAsync("compatibility_token", user.Id, null, true);
        return Ok(token);
    }
}

public sealed record LoginRequest(string Username, string Password);
public sealed record OAuthError(string Error);
