using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using TourCore.Identity.Infrastructure.Persistence;
using IdentityUser = TourCore.Identity.Infrastructure.Persistence.IdentityUser;

namespace TourCore.Identity.Infrastructure;

public sealed class IdentityLogin(
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn,
    IdentityDbContext database,
    IHttpContextAccessor accessor)
{
    public async Task<IdentityUser?> CheckAsync(string name, string password)
    {
        var user = await users.FindByNameAsync(name);
        var result = user is { IsActive: true, TwoFactorEnabled: false }
            ? await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true)
            : SignInResult.Failed;
        if (result.Succeeded)
            user!.LastLoginAtUtc = DateTime.UtcNow;

        await AuditAsync(result.IsLockedOut ? "lockout" : "login", user?.Id, null, result.Succeeded);
        return result.Succeeded ? user : null;
    }

    public async Task AuditAsync(string type, string? subject, string? client, bool success, string? actor = null)
    {
        var context = accessor.HttpContext!;
        database.SecurityEvents.Add(new IdentitySecurityEvent
        {
            EventType = type,
            SubjectId = subject,
            ActorId = actor,
            ClientId = client,
            OccurredAtUtc = DateTime.UtcNow,
            IpAddress = context.Connection.RemoteIpAddress?.ToString(),
            TraceId = context.TraceIdentifier,
            Succeeded = success
        });
        await database.SaveChangesAsync(context.RequestAborted);
    }
}
