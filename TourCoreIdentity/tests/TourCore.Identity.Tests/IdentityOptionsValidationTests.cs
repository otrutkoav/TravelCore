using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TourCore.Identity.Api.Tests;

[TestClass]
public sealed class IdentityOptionsValidationTests
{
    [TestMethod]
    public void Valid_options_are_accepted()
    {
        Assert.IsTrue(IdentityOptionsValidation.ValidateJwt(ValidJwt()));
        Assert.IsTrue(IdentityOptionsValidation.ValidateUser(ValidUser()));
    }

    [TestMethod]
    public void Jwt_without_audience_is_rejected()
    {
        var options = ValidJwt();
        options.Audiences = [];

        Assert.IsFalse(IdentityOptionsValidation.ValidateJwt(options));
    }

    [TestMethod]
    public void User_without_secret_is_rejected()
    {
        var options = ValidUser();
        options.PasswordHash = string.Empty;

        Assert.IsFalse(IdentityOptionsValidation.ValidateUser(options));
    }

    private static JwtIssuerOptions ValidJwt() => new()
    {
        Issuer = "TourCore.Local",
        Audiences = ["TourCore.Admin.Api"],
        SigningKey = new string('x', 32),
        AccessTokenMinutes = 60
    };

    private static LocalIdentityOptions ValidUser() => new()
    {
        Username = "admin",
        PasswordHash = "hash",
        Roles = ["CatalogAdmin"]
    };
}
