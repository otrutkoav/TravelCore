using TourCore.Application.Common.Errors;
using TourCore.Domain.Avia.Entities;
using TourCore.Domain.Bus.Entities;
using TourCore.Domain.Finance.Entities;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Partners.Entities;
using TourCore.Domain.Railway.Entities;
using TourCore.Domain.Seating.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Tours;
using TourCore.Domain.Transfers.Entities;
using TourCore.Domain.Transportation.Entities;
using TourCore.Product.Application.Errors;

namespace TourCore.Infrastructure.Postgres.Persistence;

public sealed record ConcurrencyConflict(string Message, string Code);

public interface IConcurrencyConflictRegistry
{
    ConcurrencyConflict Resolve(IEnumerable<Type> entityTypes);
}

public sealed class ConcurrencyConflictRegistry : IConcurrencyConflictRegistry
{
    private static readonly ConcurrencyConflict DefaultConflict = new(
        "Данные уже изменены другим пользователем. Обновите их и повторите попытку.",
        "concurrency_conflict");

    private readonly IReadOnlyDictionary<Type, ConcurrencyConflict> conflicts =
        new Dictionary<Type, ConcurrencyConflict>
        {
            [typeof(Tour)] = new(
                ProductErrorMessages.TourRevisionConflict,
                ProductErrorCode.TourRevisionConflict),
            [typeof(Hotel)] = new(ErrorMessages.HotelRevisionConflict, ErrorCode.HotelRevisionConflict),
            [typeof(HotelCategory)] = new(
                ErrorMessages.HotelCategoryRevisionConflict,
                ErrorCode.HotelCategoryRevisionConflict),
            [typeof(RoomCategory)] = new(
                ErrorMessages.RoomCategoryRevisionConflict,
                ErrorCode.RoomCategoryRevisionConflict),
            [typeof(RoomType)] = new(ErrorMessages.RoomTypeRevisionConflict, ErrorCode.RoomTypeRevisionConflict),
            [typeof(MealType)] = new(ErrorMessages.MealTypeRevisionConflict, ErrorCode.MealTypeRevisionConflict),
            [typeof(AccommodationType)] = new(
                ErrorMessages.AccommodationTypeRevisionConflict,
                ErrorCode.AccommodationTypeRevisionConflict),
            [typeof(AccommodationPlacementRule)] = new(
                ErrorMessages.AccommodationPlacementRuleRevisionConflict,
                ErrorCode.AccommodationPlacementRuleRevisionConflict),
            [typeof(AirClass)] = new(ErrorMessages.AirClassRevisionConflict, ErrorCode.AirClassRevisionConflict),
            [typeof(Aircraft)] = new(ErrorMessages.AircraftRevisionConflict, ErrorCode.AircraftRevisionConflict),
            [typeof(Airline)] = new(ErrorMessages.AirlineRevisionConflict, ErrorCode.AirlineRevisionConflict),
            [typeof(Airport)] = new(ErrorMessages.AirportRevisionConflict, ErrorCode.AirportRevisionConflict),
            [typeof(Charter)] = new(ErrorMessages.CharterRevisionConflict, ErrorCode.CharterRevisionConflict),
            [typeof(CharterSeason)] = new(
                ErrorMessages.CharterSeasonRevisionConflict,
                ErrorCode.CharterSeasonRevisionConflict),
            [typeof(BusTransfer)] = new(
                ErrorMessages.BusTransferRevisionConflict,
                ErrorCode.BusTransferRevisionConflict),
            [typeof(BusTransferPoint)] = new(
                ErrorMessages.BusTransferPointRevisionConflict,
                ErrorCode.BusTransferPointRevisionConflict),
            [typeof(BusSchedule)] = new(
                ErrorMessages.BusScheduleRevisionConflict,
                ErrorCode.BusScheduleRevisionConflict),
            [typeof(RailwayTransfer)] = new(
                ErrorMessages.RailwayTransferRevisionConflict,
                ErrorCode.RailwayTransferRevisionConflict),
            [typeof(TrainSchedule)] = new(
                ErrorMessages.TrainScheduleRevisionConflict,
                ErrorCode.TrainScheduleRevisionConflict),
            [typeof(Transfer)] = new(ErrorMessages.TransferRevisionConflict, ErrorCode.TransferRevisionConflict),
            [typeof(TransferDirection)] = new(
                ErrorMessages.TransferDirectionRevisionConflict,
                ErrorCode.TransferDirectionRevisionConflict),
            [typeof(Transport)] = new(ErrorMessages.TransportRevisionConflict, ErrorCode.TransportRevisionConflict),
            [typeof(VehiclePlan)] = new(
                ErrorMessages.VehiclePlanRevisionConflict,
                ErrorCode.VehiclePlanRevisionConflict),
            [typeof(SeatingCell)] = new(
                ErrorMessages.SeatingCellRevisionConflict,
                ErrorCode.SeatingCellRevisionConflict),
            [typeof(Rate)] = new(ErrorMessages.RateRevisionConflict, ErrorCode.RateRevisionConflict),
            [typeof(RealCourse)] = new(
                ErrorMessages.RealCourseRevisionConflict,
                ErrorCode.RealCourseRevisionConflict),
            [typeof(ServiceType)] = new(
                ErrorMessages.ServiceTypeRevisionConflict,
                ErrorCode.ServiceTypeRevisionConflict),
            [typeof(Country)] = new(ErrorMessages.CountryRevisionConflict, ErrorCode.CountryRevisionConflict),
            [typeof(Region)] = new(ErrorMessages.RegionRevisionConflict, ErrorCode.RegionRevisionConflict),
            [typeof(City)] = new(ErrorMessages.CityRevisionConflict, ErrorCode.CityRevisionConflict),
            [typeof(HotelExtraType)] = new(ErrorMessages.HotelExtraTypeRevisionConflict, ErrorCode.HotelExtraTypeRevisionConflict),
            [typeof(HotelExtraOffer)] = new(ErrorMessages.HotelExtraOfferRevisionConflict, ErrorCode.HotelExtraOfferRevisionConflict),
            [typeof(VisaDocument)] = new(ErrorMessages.VisaDocumentRevisionConflict, ErrorCode.VisaDocumentRevisionConflict),
            [typeof(VisaDeadline)] = new(ErrorMessages.VisaDeadlineRevisionConflict, ErrorCode.VisaDeadlineRevisionConflict),
            [typeof(ServiceItem)] = new(ErrorMessages.ServiceItemRevisionConflict, ErrorCode.ServiceItemRevisionConflict),
            [typeof(Excursion)] = new(ErrorMessages.ExcursionRevisionConflict, ErrorCode.ExcursionRevisionConflict),
            [typeof(ExcursionTransport)] = new(ErrorMessages.ExcursionRevisionConflict, ErrorCode.ExcursionRevisionConflict),
            [typeof(ExcursionStartHotel)] = new(ErrorMessages.ExcursionRevisionConflict, ErrorCode.ExcursionRevisionConflict),
            [typeof(Partner)] = new(ErrorMessages.PartnerRevisionConflict, ErrorCode.PartnerRevisionConflict),
            [typeof(PartnerRole)] = new(ErrorMessages.PartnerRevisionConflict, ErrorCode.PartnerRevisionConflict),
            [typeof(PartnerGroup)] = new(ErrorMessages.PartnerGroupRevisionConflict, ErrorCode.PartnerGroupRevisionConflict),
            [typeof(GeoPoint)] = new(ErrorMessages.GeoPointRevisionConflict, ErrorCode.GeoPointRevisionConflict),
            [typeof(GeoPointClass)] = new(ErrorMessages.GeoPointClassRevisionConflict, ErrorCode.GeoPointClassRevisionConflict),
            [typeof(Resort)] = new(ErrorMessages.ResortRevisionConflict, ErrorCode.ResortRevisionConflict)
        };

    public ConcurrencyConflict Resolve(IEnumerable<Type> entityTypes)
    {
        foreach (var entityType in entityTypes)
        {
            if (conflicts.TryGetValue(entityType, out var conflict))
                return conflict;
        }

        return DefaultConflict;
    }
}
