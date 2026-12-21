using Microsoft.EntityFrameworkCore;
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

namespace TourCore.Infrastructure.Postgres.Persistence;

public sealed class TourCoreDbContext : DbContext
{
    public TourCoreDbContext(DbContextOptions<TourCoreDbContext> options)
        : base(options) { }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Resort> Resorts => Set<Resort>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<PartnerRole> PartnerRoles => Set<PartnerRole>();
    public DbSet<PartnerGroup> PartnerGroups => Set<PartnerGroup>();
    public DbSet<GeoPointClass> GeoPointClasses => Set<GeoPointClass>();
    public DbSet<GeoPoint> GeoPoints => Set<GeoPoint>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<MealType> MealTypes => Set<MealType>();
    public DbSet<RoomCategory> RoomCategories => Set<RoomCategory>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<HotelCategory> HotelCategories => Set<HotelCategory>();
    public DbSet<AccommodationType> AccommodationTypes => Set<AccommodationType>();
    public DbSet<AccommodationPlacementRule> AccommodationPlacementRules =>
        Set<AccommodationPlacementRule>();
    public DbSet<AccommodationPlacementRuleAgeRange> AccommodationPlacementRuleAgeRanges =>
        Set<AccommodationPlacementRuleAgeRange>();
    public DbSet<Rate> Rates => Set<Rate>();
    public DbSet<RealCourse> RealCourses => Set<RealCourse>();
    public DbSet<AirClass> AirClasses => Set<AirClass>();
    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
    public DbSet<Airline> Airlines => Set<Airline>();
    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Charter> Charters => Set<Charter>();
    public DbSet<CharterSeason> CharterSeasons => Set<CharterSeason>();
    public DbSet<BusTransfer> BusTransfers => Set<BusTransfer>();
    public DbSet<BusTransferPoint> BusTransferPoints => Set<BusTransferPoint>();
    public DbSet<BusSchedule> BusSchedules => Set<BusSchedule>();
    public DbSet<RailwayTransfer> RailwayTransfers => Set<RailwayTransfer>();
    public DbSet<TrainSchedule> TrainSchedules => Set<TrainSchedule>();
    public DbSet<Transport> Transports => Set<Transport>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<TransferDirection> TransferDirections => Set<TransferDirection>();
    public DbSet<SeatingCell> SeatingCells => Set<SeatingCell>();
    public DbSet<VehiclePlan> VehiclePlans => Set<VehiclePlan>();
    public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
    public DbSet<ServiceVariant> ServiceVariants => Set<ServiceVariant>();
    public DbSet<Excursion> Excursions => Set<Excursion>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();
    public DbSet<TourType> TourTypes => Set<TourType>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourAvailableDate> TourAvailableDates => Set<TourAvailableDate>();
    public DbSet<TourService> TourServices => Set<TourService>();
    public DbSet<TourFlightGroup> TourFlightGroups => Set<TourFlightGroup>();
    public DbSet<TourFlight> TourFlights => Set<TourFlight>();
    public DbSet<TourFlightRestriction> TourFlightRestrictions => Set<TourFlightRestriction>();
    public DbSet<TourHotelGroup> TourHotelGroups => Set<TourHotelGroup>();
    public DbSet<TourHotel> TourHotels => Set<TourHotel>();
    public DbSet<TourHotelDuration> TourHotelDurations => Set<TourHotelDuration>();
    public DbSet<TourHotelAllowedHotel> TourHotelAllowedHotels => Set<TourHotelAllowedHotel>();
    public DbSet<TourHotelCity> TourHotelCities => Set<TourHotelCity>();
    public DbSet<TourBusTransfer> TourBusTransfers => Set<TourBusTransfer>();
    public DbSet<TourBusTransferDepartureCountry> TourBusTransferDepartureCountries =>
        Set<TourBusTransferDepartureCountry>();
    public DbSet<TourBusTransferDepartureCity> TourBusTransferDepartureCities =>
        Set<TourBusTransferDepartureCity>();
    public DbSet<TourBusTransferArrivalCountry> TourBusTransferArrivalCountries =>
        Set<TourBusTransferArrivalCountry>();
    public DbSet<TourBusTransferArrivalCity> TourBusTransferArrivalCities =>
        Set<TourBusTransferArrivalCity>();
    public DbSet<TourBusTransferOption> TourBusTransferOptions => Set<TourBusTransferOption>();
    public DbSet<TourBusTransferBoardingPoint> TourBusTransferBoardingPoints =>
        Set<TourBusTransferBoardingPoint>();
    public DbSet<TourBusTransferTransport> TourBusTransferTransports =>
        Set<TourBusTransferTransport>();
    public DbSet<TourRailwayTransfer> TourRailwayTransfers => Set<TourRailwayTransfer>();
    public DbSet<TourRailwayTransferDepartureCountry> TourRailwayTransferDepartureCountries =>
        Set<TourRailwayTransferDepartureCountry>();
    public DbSet<TourRailwayTransferDepartureCity> TourRailwayTransferDepartureCities =>
        Set<TourRailwayTransferDepartureCity>();
    public DbSet<TourRailwayTransferArrivalCountry> TourRailwayTransferArrivalCountries =>
        Set<TourRailwayTransferArrivalCountry>();
    public DbSet<TourRailwayTransferArrivalCity> TourRailwayTransferArrivalCities =>
        Set<TourRailwayTransferArrivalCity>();
    public DbSet<TourRailwayTransferOption> TourRailwayTransferOptions =>
        Set<TourRailwayTransferOption>();
    public DbSet<TourRailwayTransferTransport> TourRailwayTransferTransports =>
        Set<TourRailwayTransferTransport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourCoreDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
