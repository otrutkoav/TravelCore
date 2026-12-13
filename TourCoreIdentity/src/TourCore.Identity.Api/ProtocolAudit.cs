using TourCore.Identity.Infrastructure;
using OpenIddict.Server;
using static OpenIddict.Server.OpenIddictServerEvents;

namespace TourCore.Identity.Api;

internal sealed class ProtocolAudit(IdentityLogin login) :
    IOpenIddictServerHandler<ApplyTokenResponseContext>,
    IOpenIddictServerHandler<ApplyRevocationResponseContext>
{
    public async ValueTask HandleAsync(ApplyTokenResponseContext context)
    {
        if (context.Response.AccessToken is not null)
            await login.AuditAsync("token_issued", null, context.Request?.ClientId, true);
    }

    public async ValueTask HandleAsync(ApplyRevocationResponseContext context)
    {
        if (context.Error is null && context.Request?.ClientId is { Length: <= 100 } client)
            await login.AuditAsync("revocation_request", null, client, true);
    }
}
