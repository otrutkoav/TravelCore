using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Avia.Entities;
using TourCore.Domain.Bus.Entities;
using TourCore.Domain.Finance.Entities;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Railway.Entities;
using TourCore.Domain.Seating.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Tours;
using TourCore.Domain.Transfers.Entities;
using TourCore.Domain.Transportation.Entities;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
public sealed class ConcurrencyConflictRegistryTests
{
    private readonly ConcurrencyConflictRegistry registry = new();

    [TestMethod]
    [DataRow(typeof(Tour), "tour_revision_conflict")]
    [DataRow(typeof(Hotel), "hotel_revision_conflict")]
    [DataRow(typeof(HotelCategory), "hotel_category_revision_conflict")]
    [DataRow(typeof(RoomCategory), "room_category_revision_conflict")]
    [DataRow(typeof(RoomType), "room_type_revision_conflict")]
    [DataRow(typeof(MealType), "meal_type_revision_conflict")]
    [DataRow(typeof(AccommodationType), "accommodation_type_revision_conflict")]
    [DataRow(typeof(AccommodationPlacementRule), "accommodation_placement_rule_revision_conflict")]
    [DataRow(typeof(AirClass), "air_class_revision_conflict")]
    [DataRow(typeof(Aircraft), "aircraft_revision_conflict")]
    [DataRow(typeof(Airline), "airline_revision_conflict")]
    [DataRow(typeof(Airport), "airport_revision_conflict")]
    [DataRow(typeof(Charter), "charter_revision_conflict")]
    [DataRow(typeof(CharterSeason), "charter_season_revision_conflict")]
    [DataRow(typeof(BusTransfer), "bus_transfer_revision_conflict")]
    [DataRow(typeof(BusTransferPoint), "bus_transfer_point_revision_conflict")]
    [DataRow(typeof(BusSchedule), "bus_schedule_revision_conflict")]
    [DataRow(typeof(RailwayTransfer), "railway_transfer_revision_conflict")]
    [DataRow(typeof(TrainSchedule), "train_schedule_revision_conflict")]
    [DataRow(typeof(Transfer), "transfer_revision_conflict")]
    [DataRow(typeof(TransferDirection), "transfer_direction_revision_conflict")]
    [DataRow(typeof(Transport), "transport_revision_conflict")]
    [DataRow(typeof(VehiclePlan), "vehicle_plan_revision_conflict")]
    [DataRow(typeof(SeatingCell), "seating_cell_revision_conflict")]
    [DataRow(typeof(Rate), "rate_revision_conflict")]
    [DataRow(typeof(RealCourse), "real_course_revision_conflict")]
    [DataRow(typeof(ServiceType), "service_type_revision_conflict")]
    [DataRow(typeof(Country), "country_revision_conflict")]
    [DataRow(typeof(Region), "region_revision_conflict")]
    [DataRow(typeof(City), "city_revision_conflict")]
    [DataRow(typeof(GeoPoint), "geo_point_revision_conflict")]
    [DataRow(typeof(GeoPointClass), "geo_point_class_revision_conflict")]
    [DataRow(typeof(Resort), "resort_revision_conflict")]
    public void Resolve_returns_stable_entity_code(Type entityType, string expectedCode)
    {
        var result = registry.Resolve([entityType]);

        Assert.AreEqual(expectedCode, result.Code);
    }

    [TestMethod]
    public void Resolve_returns_generic_conflict_for_unknown_entity()
    {
        var result = registry.Resolve([typeof(ConcurrencyConflictRegistryTests)]);

        Assert.AreEqual("concurrency_conflict", result.Code);
    }
}
