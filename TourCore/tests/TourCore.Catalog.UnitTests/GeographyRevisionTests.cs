using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class GeographyRevisionTests
{
    [TestMethod]
    public void Geography_entities_increment_revision_on_update()
    {
        var now = DateTime.UtcNow;
        var country = new Country("Россия", "Russia", "RU", "RU", "RUS", 0, now);
        var region = new Region(1, "Москва", "MOW", now);
        var city = new City(1, "Москва", "Moscow", "MOW", 0, true, now);
        var resort = new Resort(1, "Сочи", now, "Sochi");
        var pointClass = new GeoPointClass("Вокзал", now);
        var point = new GeoPoint(1, 2, "Главный", now);
        Assert.AreEqual(1L, pointClass.Revision);
        Assert.AreEqual(1L, point.Revision);
        pointClass.Update("  Порт  ", now);
        point.Update(3, 4, "  Морской  ", now, " ");
        Assert.AreEqual(("Порт", 2L), (pointClass.Name, pointClass.Revision));
        Assert.AreEqual(("Морской", 3, 4, 2L), (point.Name, point.ClassId, point.CityId, point.Revision));
        Assert.IsNull(point.NameEn);

        country.Update("Россия", "Russia", "RU", "RU", "RUS", 0, now.AddMinutes(1));
        region.Update(1, "Москва", "MOW", now.AddMinutes(1));
        city.Update(1, "Москва", "Moscow", "MOW", 0, true, now.AddMinutes(1));
        resort.Update(1, "Сочи", now.AddMinutes(1), "Sochi");

        Assert.AreEqual(2L, country.Revision);
        Assert.AreEqual(2L, region.Revision);
        Assert.AreEqual(2L, city.Revision);
        Assert.AreEqual(2L, resort.Revision);
    }
}
