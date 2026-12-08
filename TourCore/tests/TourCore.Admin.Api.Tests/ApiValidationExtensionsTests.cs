using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.ServiceDefaults;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class ApiValidationExtensionsTests
{
    [TestMethod]
    public void Creates_stable_validation_details_without_duplicate_messages()
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("PageSize", "Значение вне диапазона.");
        modelState.AddModelError("PageSize", "Значение вне диапазона.");
        modelState.AddModelError(string.Empty, string.Empty);

        var details = ApiValidationExtensions.CreateValidationDetails(modelState);

        CollectionAssert.AreEqual(
            new[] { "Значение вне диапазона." },
            details["PageSize"]);
        CollectionAssert.AreEqual(
            new[] { "Некорректный формат значения." },
            details["Request"]);
    }
}
