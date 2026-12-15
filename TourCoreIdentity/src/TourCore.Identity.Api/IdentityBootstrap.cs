using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using TourCore.Identity.Infrastructure.Persistence;
using TourCore.Identity.Application;
using IdentityUser = TourCore.Identity.Infrastructure.Persistence.IdentityUser;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace TourCore.Identity.Api;

internal static class IdentityBootstrap
{
    public static async Task RecoverLocalAdminAsync(WebApplication app)
    {
        if (!app.Environment.IsDevelopment() || Console.IsOutputRedirected || Console.IsInputRedirected)
            throw new InvalidOperationException("Run interactively in Development only.");

        if (!IdentityDatabaseOptions.IsLocal(app.Configuration.GetConnectionString("IdentityDb")))
            throw new InvalidOperationException("Local PostgreSQL is required.");

        await using var scope = app.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByNameAsync("admin");
        if (admin is not { IsActive: true } || !await users.IsInRoleAsync(admin, AccountAdministration.Administrator))
            throw new InvalidOperationException("Active local administrator not found.");

        var code = await users.GeneratePasswordResetTokenAsync(admin);
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        db.SecurityEvents.Add(new IdentitySecurityEvent
        {
            EventType = "local_admin_recovery",
            SubjectId = admin.Id,
            OccurredAtUtc = DateTime.UtcNow,
            Succeeded = true
        });
        await db.SaveChangesAsync();
        Console.WriteLine("Одноразовый код для admin на 15 минут. Не публикуйте его и не отправляйте в чат.");
        Console.WriteLine(code);
    }

    public static async Task RunAsync(WebApplication app, bool initializeManagement)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<IdentityDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var config = app.Configuration;
        if (app.Environment.IsDevelopment() && config.GetValue<bool>("IdentityServer:EnablePasswordCompatibilityFlow"))
        {
            var local = config.GetSection(LocalIdentityOptions.SectionName).Get<LocalIdentityOptions>()!;
            var users = services.GetRequiredService<UserManager<IdentityUser>>();
            if (await users.FindByNameAsync(local.Username) is null)
            {
                if (!IdentityOptionsValidation.ValidateUser(local) ||
                    !local.PasswordHash.StartsWith("pbkdf2-sha256$", StringComparison.Ordinal))
                    throw new InvalidOperationException("Set Identity:LocalUser:PasswordHash before importing the development account.");

                var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
                foreach (var role in local.Roles)
                {
                    if (!await roles.RoleExistsAsync(role))
                        EnsureSuccess(await roles.CreateAsync(new IdentityRole(role)));
                }

                var user = new IdentityUser
                {
                    UserName = local.Username,
                    Email = "admin@localhost.invalid",
                    CreatedAtUtc = DateTime.UtcNow,
                    PasswordHash = local.PasswordHash
                };
                EnsureSuccess(await users.CreateAsync(user));
                EnsureSuccess(await users.AddToRolesAsync(user, local.Roles));
            }
        }

        var applications = services.GetRequiredService<IOpenIddictApplicationManager>();
        if (initializeManagement)
            await InitializeManagementAsync(app, services, applications);

        await RegisterAdminAsync(app, applications);
        if (app.Environment.IsDevelopment() && await applications.FindByClientIdAsync("admin-swagger") is null)
        {
            await applications.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "admin-swagger",
                ClientType = ClientTypes.Public,
                ConsentType = ConsentTypes.Implicit,
                RedirectUris = { new Uri("https://localhost:7079/swagger/oauth2-redirect.html") },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Token,
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.ResponseTypes.Code,
                    Permissions.Prefixes.Scope + "tourcore.admin"
                }
            });
        }

        var secret = config["IdentityServer:ServiceClientSecret"];
        if (!string.IsNullOrEmpty(secret) && await applications.FindByClientIdAsync("catalog-reader") is null)
        {
            if (secret.Length < 32)
                throw new InvalidOperationException("ServiceClientSecret must contain at least 32 characters.");

            await applications.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "catalog-reader",
                ClientSecret = secret,
                ClientType = ClientTypes.Confidential,
                Permissions =
                {
                    Permissions.Endpoints.Token,
                    Permissions.Endpoints.Revocation,
                    Permissions.GrantTypes.ClientCredentials,
                    Permissions.Prefixes.Scope + "tourcore.admin"
                }
            });
        }

        await transaction.CommitAsync();
    }

    private static async Task RegisterAdminAsync(WebApplication app, IOpenIddictApplicationManager applications)
    {
        var redirect = app.Configuration["IdentityServer:AdminRedirectUri"];
        if (string.IsNullOrWhiteSpace(redirect))
            return;

        if (!Uri.TryCreate(redirect, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && !(app.Environment.IsDevelopment() && uri.IsLoopback && uri.Scheme == "http")))
            throw new InvalidOperationException("Set an HTTPS AdminRedirectUri.");

        const string id = "admin-ui";
        var existing = await applications.FindByClientIdAsync(id);
        var descriptor = new OpenIddictApplicationDescriptor();
        if (existing is not null)
        {
            await applications.PopulateAsync(descriptor, existing);
            if (descriptor.ClientType != ClientTypes.Public || !descriptor.RedirectUris.SetEquals([uri]))
                throw new InvalidOperationException("Check the registered admin-ui redirect URI before updating permissions.");
        }

        descriptor.ClientId = id;
        descriptor.ClientType = ClientTypes.Public;
        descriptor.ConsentType = ConsentTypes.Implicit;
        descriptor.RedirectUris.Add(uri);
        descriptor.PostLogoutRedirectUris.Add(uri);
        descriptor.Permissions.UnionWith([
            Permissions.Endpoints.Authorization,
            Permissions.Endpoints.Token,
            Permissions.Endpoints.Revocation,
            Permissions.Endpoints.EndSession,
            Permissions.GrantTypes.AuthorizationCode,
            Permissions.GrantTypes.RefreshToken,
            Permissions.ResponseTypes.Code,
            Permissions.Prefixes.Scope + "tourcore.admin",
            Permissions.Prefixes.Scope + ManagementAuthorization.Scope
        ]);
        if (existing is null)
            await applications.CreateAsync(descriptor);
        else
            await applications.UpdateAsync(existing, descriptor);
    }

    private static async Task InitializeManagementAsync(
        WebApplication app,
        IServiceProvider services,
        IOpenIddictApplicationManager applications)
    {
        var redirect = app.Configuration["IdentityServer:ManagementRedirectUri"];
        if (!Uri.TryCreate(redirect, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidOperationException("Set an HTTPS ManagementRedirectUri.");

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        const string role = AccountAdministration.Administrator;
        if (!await roles.RoleExistsAsync(role))
        {
            var admin = app.Environment.IsDevelopment()
                ? await users.FindByNameAsync("admin")
                : await users.FindByIdAsync(app.Configuration["IdentityServer:FirstAdministratorId"]
                    ?? throw new InvalidOperationException("Set FirstAdministratorId."));
            if (admin is not { IsActive: true })
                throw new InvalidOperationException("An active account is required for management setup.");

            EnsureSuccess(await roles.CreateAsync(new IdentityRole(role)));
            EnsureSuccess(await users.AddToRoleAsync(admin, role));
            EnsureSuccess(await users.UpdateSecurityStampAsync(admin));
        }

        await RegisterManagementClientAsync(applications, ManagementAuthorization.Client, uri);
    }

    private static async Task RegisterManagementClientAsync(
        IOpenIddictApplicationManager applications, string client, Uri uri)
    {
        if (await applications.FindByClientIdAsync(client) is null)
        {
            await applications.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = client,
                ClientType = ClientTypes.Public,
                ConsentType = ConsentTypes.Implicit,
                RedirectUris = { uri },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Token,
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.ResponseTypes.Code,
                    Permissions.Prefixes.Scope + ManagementAuthorization.Scope
                }
            });
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(error => error.Code)));
    }
}

internal sealed class DevelopmentPasswordHasher(IPasswordVerifier verifier) : PasswordHasher<IdentityUser>
{
    public override PasswordVerificationResult VerifyHashedPassword(
        IdentityUser user,
        string hashedPassword,
        string providedPassword)
    {
        if (!hashedPassword.StartsWith("pbkdf2-sha256$", StringComparison.Ordinal))
            return base.VerifyHashedPassword(user, hashedPassword, providedPassword);

        return verifier.Verify(providedPassword, hashedPassword)
            ? PasswordVerificationResult.SuccessRehashNeeded
            : PasswordVerificationResult.Failed;
    }
}
