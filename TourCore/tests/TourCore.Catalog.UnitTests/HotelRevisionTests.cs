using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Hotels.Entities;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class HotelRevisionTests
{
    [TestMethod]
    public void Update_increments_revision()
    {
        var now = DateTime.UtcNow;
        var hotel = new Hotel(1, 2, "Отель", "5", now, code: "HOTEL");

        hotel.Update(1, 2, "Обновлённый отель", "5", now.AddMinutes(1), code: "HOTEL");

        Assert.AreEqual(2L, hotel.Revision);
    }
}
