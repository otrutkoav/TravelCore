using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace TourCore.Identity.Api;

public static class IdentityRegistration
{
    public static IServiceCollection AddIdentityTokenIssuer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtIssuerOptions>()
            .Bind(configuration.GetSection(JwtIssuerOptions.SectionName))
            .Validate(IdentityOptionsValidation.ValidateJwt, IdentityOptionsValidation.JwtError)
            .ValidateOnStart();
        services.AddSingleton<IPasswordVerifier, Pbkdf2PasswordVerifier>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
        return services;
    }

}

internal static class IdentityOptionsValidation
{
    public const string JwtError = "Authentication:Jwt requires issuer, audience, a signing key of at least 32 characters, and an access token lifetime from 1 to 1440 minutes.";

    public static bool ValidateJwt(JwtIssuerOptions options) =>
        !string.IsNullOrWhiteSpace(options.Issuer) &&
        (options.Audiences ?? [])
            .Append(options.Audience)
            .Any(audience => !string.IsNullOrWhiteSpace(audience)) &&
        options.SigningKey is { Length: >= 32 } &&
        options.AccessTokenMinutes is >= 1 and <= 1440;

    public static bool ValidateUser(LocalIdentityOptions options) =>
        !string.IsNullOrWhiteSpace(options.Username) &&
        !string.IsNullOrWhiteSpace(options.PasswordHash) &&
        options.Roles is { Length: > 0 } &&
        options.Roles.All(role => !string.IsNullOrWhiteSpace(role));
}

public interface IPasswordVerifier
{
    bool Verify(string password, string encodedHash);
}

public sealed class Pbkdf2PasswordVerifier : IPasswordVerifier
{
    public bool Verify(string password, string encodedHash)
    {
        var parts = encodedHash.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" ||
            !int.TryParse(parts[1], out var iterations) || iterations is < 100_000 or > 5_000_000)
            return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            if (salt.Length < 16 || expected.Length < 32)
                return false;

            var actual = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

public interface IAccessTokenIssuer
{
    TokenResponse Issue(string username, IReadOnlyCollection<string> roles);
    TokenResponse IssuePricing(string username, IReadOnlyCollection<string> roles);
}

public sealed class JwtAccessTokenIssuer(IOptions<JwtIssuerOptions> options) : IAccessTokenIssuer
{
    private readonly JwtIssuerOptions _options = options.Value;

    public TokenResponse Issue(string username, IReadOnlyCollection<string> roles)
    {
        return IssueFor(username, roles, _options.Audiences.Append(_options.Audience), _options.AccessTokenMinutes);
    }

    public TokenResponse IssuePricing(string username, IReadOnlyCollection<string> roles)
    {
        return IssueFor(username, roles.Where(role => role.StartsWith("Pricing", StringComparison.Ordinal)).ToArray(),
            ["TourCore.Pricing.Api"], 5);
    }

    private TokenResponse IssueFor(string username, IReadOnlyCollection<string> roles, IEnumerable<string> targets, int minutes)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(minutes);
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, username), new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")) };
        claims.AddRange(roles.Select(role => new Claim("role", role)));
        var audiences = targets
            .Where(audience => !string.IsNullOrWhiteSpace(audience))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var payload = new JwtPayload(_options.Issuer, null, claims, now, expires);
        foreach (var audience in audiences)
            payload.AddClaim(new Claim(JwtRegisteredClaimNames.Aud, audience));
        var header = new JwtHeader(new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey)),
            SecurityAlgorithms.HmacSha256));
        var token = new JwtSecurityToken(header, payload);
        return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", checked((int)(expires - now).TotalSeconds), username, roles.ToArray());
    }
}

public sealed record TokenResponse(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("expires_in")] int ExpiresIn,
    string Username,
    string[] Roles);
