using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Services.Entities;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class InsuranceCoverageTests
{
    [TestMethod]
    public void Monetary_terms_require_a_currency_and_preserve_precision()
    {
        var profile = new CoverageDetails("Travel", "World", ["Cancellation"], null, null, null);
        Assert.IsTrue(profile.HasValidAmounts());
        Assert.IsFalse((profile with { RateId = 1 }).HasValidAmounts());
        Assert.IsFalse((profile with { InsuredAmount = 100 }).HasValidAmounts());
        var amount = profile with { InsuredAmount = 100, RateId = 1, Deductible = 0 };
        Assert.IsTrue(amount.HasValidAmounts());
        Assert.IsFalse((amount with { Deductible = 101 }).HasValidAmounts());
        Assert.IsFalse((amount with { Deductible = -1 }).HasValidAmounts());
        Assert.IsFalse((amount with { InsuredAmount = 0 }).HasValidAmounts());
        Assert.IsFalse((amount with { InsuredAmount = 1.005m }).HasValidAmounts());
        Assert.IsFalse((amount with { InsuredAmount = 10_000_000_000_000m }).HasValidAmounts());
    }
}
