using Microsoft.AspNetCore.Authorization;
using OpenIddict.Abstractions;
using OpenIddict.Validation.AspNetCore;
using TourCore.Identity.Application;

namespace TourCore.Identity.Api;

internal sealed class ManagementAuthorization(IAccountStore accounts, IHttpContextAccessor accessor)
    : AuthorizationHandler<ManagementAuthorization.Requirement>
{
    public const string Policy = "Identity.Manage";
    public const string SelfService = "Identity.SelfService";
    public const string Scope = "identity.manage";
    public const string Client = "identity-admin";
    public const string WebClient = "identity-admin-ui";
    public const string Audience = "TourCore.Identity.Api";

    public sealed record Requirement : IAuthorizationRequirement;

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(SelfService, policy => policy
            .AddAuthenticationSchemes(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .RequireClaim(OpenIddictConstants.Claims.Subject)
            .RequireAssertion(context => context.User.HasAudience(Audience) && context.User.HasScope(Scope)));

        options.AddPolicy(Policy, policy => policy
            .AddAuthenticationSchemes(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .AddRequirements(new Requirement()));
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, Requirement requirement)
    {
        var user = context.User;
        if (user.GetClaim(OpenIddictConstants.Claims.Subject) is { } id &&
            user.HasAudience(Audience) && user.HasScope(Scope) &&
            user.HasClaim(OpenIddictConstants.Claims.Role, AccountAdministration.Administrator) &&
            await accounts.IsAdministratorAsync(id, accessor.HttpContext!.RequestAborted))
            context.Succeed(requirement);
    }
}
