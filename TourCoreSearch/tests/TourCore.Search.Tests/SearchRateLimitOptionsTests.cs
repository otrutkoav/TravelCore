using System.ComponentModel.DataAnnotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Search.Api;

namespace TourCore.Search.Tests;

[TestClass]
public sealed class SearchRateLimitOptionsTests
{
    [TestMethod]
    public void Defaults_are_valid_and_bounded()
    {
        var options = new SearchRateLimitOptions();

        Assert.IsTrue(Validate(options));
        Assert.AreEqual(20, options.SearchPermitLimit);
        Assert.AreEqual(60, options.FiltersPermitLimit);
        Assert.AreEqual(60, options.WindowSeconds);
    }

    [DataTestMethod]
    [DataRow(0, 60, 60)]
    [DataRow(20, 0, 60)]
    [DataRow(20, 60, 0)]
    public void Values_outside_bounds_are_invalid(
        int searchLimit,
        int filtersLimit,
        int windowSeconds)
    {
        var options = new SearchRateLimitOptions
        {
            SearchPermitLimit = searchLimit,
            FiltersPermitLimit = filtersLimit,
            WindowSeconds = windowSeconds
        };

        Assert.IsFalse(Validate(options));
    }

    private static bool Validate(SearchRateLimitOptions options) =>
        Validator.TryValidateObject(
            options,
            new ValidationContext(options),
            new List<ValidationResult>(),
            validateAllProperties: true);
}
