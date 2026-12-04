using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TourCore.Identity.Api.Tests;

[TestClass]
public sealed class LoginRateLimitOptionsTests
{
    [TestMethod]
    public void Defaults_AreValidAndRestrictive()
    {
        var options = new LoginRateLimitOptions();

        Assert.IsTrue(Validate(options));
        Assert.AreEqual(5, options.PermitLimit);
        Assert.AreEqual(60, options.WindowSeconds);
    }

    [DataTestMethod]
    [DataRow(0, 60)]
    [DataRow(5, 0)]
    [DataRow(1001, 60)]
    [DataRow(5, 3601)]
    public void ValuesOutsideBounds_AreInvalid(int permitLimit, int windowSeconds)
    {
        var options = new LoginRateLimitOptions
        {
            PermitLimit = permitLimit,
            WindowSeconds = windowSeconds
        };

        Assert.IsFalse(Validate(options));
    }

    private static bool Validate(LoginRateLimitOptions options)
    {
        return Validator.TryValidateObject(
            options,
            new ValidationContext(options),
            new List<ValidationResult>(),
            validateAllProperties: true);
    }
}
