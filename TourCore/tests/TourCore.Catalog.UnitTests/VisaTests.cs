using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class VisaTests
{
    [TestMethod]
    public void Only_visa_requires_destination_without_city_and_schedule()
    {
        const int visa = (int)ServiceTypeEnum.Visa;
        var empty = new ServiceItemDetails("Visitor", null, null, null, null, null, null, null, false);
        Assert.IsTrue(empty.IsValidForClass(101));
        Assert.IsFalse(empty.IsValidForClass(visa));
        var destination = empty with { CountryId = 12 };
        Assert.IsTrue(destination.IsValidForClass(visa));
        Assert.IsFalse((destination with { CityId = 5 }).IsValidForClass(visa));
        Assert.IsFalse((destination with { TimeFrom = new TimeOnly(10, 0) }).IsValidForClass(visa));
    }
}
