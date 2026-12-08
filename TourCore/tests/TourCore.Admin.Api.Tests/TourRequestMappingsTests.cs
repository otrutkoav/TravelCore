using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers.Tours;
using TourCore.Contracts.Tours;
using ApplicationSortDirection = TourCore.Application.Common.Queries.SortDirection;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class TourRequestMappingsTests
{
    [TestMethod]
    public void Update_tour_request_maps_every_field_and_route_id()
    {
        var date = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc);
        var request = new UpdateTourRequest
        {
            Revision = 17,
            Name = "Тур",
            Status = 2,
            CurrencyId = 1,
            DateMode = 2,
            AvailableDates = [date],
            TourTypeIds = [3, 4],
            DescriptionUrl = "https://example.test/tour",
            DescriptionHtml = "<p>Описание</p>",
            BookingConditionsHtml = "<p>Условия</p>"
        };

        var command = request.ToCommand(100000001);

        Assert.AreEqual(100000001, command.Id);
        Assert.AreEqual(request.Revision, command.ExpectedRevision);
        Assert.AreEqual(request.Name, command.Name);
        Assert.AreEqual(request.Status, command.Status);
        Assert.AreEqual(request.CurrencyId, command.CurrencyId);
        Assert.AreEqual(request.DateMode, command.DateMode);
        CollectionAssert.AreEqual(request.AvailableDates.ToArray(), command.AvailableDates.ToArray());
        CollectionAssert.AreEqual(request.TourTypeIds.ToArray(), command.TourTypeIds.ToArray());
        Assert.AreEqual(request.DescriptionUrl, command.DescriptionUrl);
        Assert.AreEqual(request.DescriptionHtml, command.DescriptionHtml);
        Assert.AreEqual(request.BookingConditionsHtml, command.BookingConditionsHtml);
    }

    [TestMethod]
    public void Tour_list_request_preserves_http_defaults_and_maps_sorting()
    {
        var request = new GetToursRequest
        {
            SortBy = "Name",
            SortDirection = SortDirection.Desc
        };

        var query = request.ToQuery();

        Assert.AreEqual(1, query.Page);
        Assert.AreEqual(20, query.PageSize);
        Assert.AreEqual("Name", query.SortBy);
        Assert.AreEqual(ApplicationSortDirection.Desc, query.SortDirection);
    }

    [TestMethod]
    public void Tour_type_update_uses_route_id()
    {
        var request = new UpdateTourTypeRequest
        {
            Name = "Пляжный",
            ParentId = 7
        };

        var command = request.ToCommand(9);

        Assert.AreEqual(9, command.Id);
        Assert.AreEqual(request.Name, command.Name);
        Assert.AreEqual(request.ParentId, command.ParentId);
    }

    [TestMethod]
    public void Tour_service_request_maps_route_ids_and_expected_revision()
    {
        var request = new UpdateTourServiceRequest
        {
            ExpectedTourRevision = 12,
            Name = "Перелёт",
            PricePackageId = 8
        };

        var command = request.ToCommand(100000001, 42);

        Assert.AreEqual(100000001, command.TourId);
        Assert.AreEqual(42, command.Id);
        Assert.AreEqual(12, command.ExpectedTourRevision);
        Assert.AreEqual(request.Name, command.Name);
        Assert.AreEqual(request.PricePackageId, command.PricePackageId);
    }

    [TestMethod]
    public void Specialized_request_maps_expected_revision_and_route_ids()
    {
        var request = new ReplaceTourFlightsRequest
        {
            ExpectedTourRevision = 21,
            Groups =
            [
                new TourFlightGroupRequest
                {
                    Name = "Основной",
                    OrderIndex = 1,
                    Flights = [new TourFlightRequest { OrderIndex = 1, FlightIds = [77] }]
                }
            ]
        };

        var command = request.ToCommand(100000001, 5);

        Assert.AreEqual(100000001, command.TourId);
        Assert.AreEqual(5, command.TourServiceId);
        Assert.AreEqual(21, command.ExpectedTourRevision);
        Assert.AreEqual(77, command.Groups.Single().Flights.Single().FlightIds.Single());
    }
}
