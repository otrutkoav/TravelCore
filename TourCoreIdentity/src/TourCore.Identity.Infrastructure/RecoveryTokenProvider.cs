using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using TokenOptionsFactory = Microsoft.Extensions.Options.Options;
using Account = TourCore.Identity.Infrastructure.Persistence.IdentityUser;

namespace TourCore.Identity.Infrastructure;

internal sealed class RecoveryTokenProvider(
    IDataProtectionProvider protection,
    ILogger<DataProtectorTokenProvider<Account>> logger)
    : DataProtectorTokenProvider<Account>(protection, TokenOptionsFactory.Create(new DataProtectionTokenProviderOptions
    {
        Name = ProviderName,
        TokenLifespan = PasswordService.Lifetime
    }), logger)
{
    internal const string ProviderName = "TourCore.PasswordRecovery";
}
