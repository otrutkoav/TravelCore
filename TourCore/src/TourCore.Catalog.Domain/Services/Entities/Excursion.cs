using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Geography.Entities;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed record ExcursionDetails(
    string Name, string NameEn, string Code, int CityId,
    string MeetingPoint, string EndPoint, string Description,
    TimeOnly? TimeFrom, TimeOnly? TimeTo, int? EndDayOffset,
    bool AllowsWithoutTransport, int[] TransportIds, int[] StartHotelIds, bool IsDisabled)
{
    public static bool ValidIds(int[] values)
    {
        return values != null && values.All(id => id > 0) && values.Distinct().Count() == values.Length;
    }
}

public sealed class Excursion : AuditableEntity
{
    public const int NameLength = 200;
    public const int CodeLength = 50;
    public const int PlaceLength = 500;
    public const int DescriptionLength = 4000;

    private readonly List<ExcursionTransport> _transports = [];
    private readonly List<ExcursionStartHotel> _startHotels = [];

    public long Revision { get; private set; }
    public string Name { get; private set; }
    public string NameEn { get; private set; }
    public string Code { get; private set; }
    public int CityId { get; private set; }
    public City City { get; private set; }
    public string MeetingPoint { get; private set; }
    public string EndPoint { get; private set; }
    public string Description { get; private set; }
    public TimeOnly? TimeFrom { get; private set; }
    public TimeOnly? TimeTo { get; private set; }
    public int? EndDayOffset { get; private set; }
    public bool AllowsWithoutTransport { get; private set; }
    public bool IsDisabled { get; private set; }
    public IReadOnlyCollection<ExcursionTransport> Transports => _transports.AsReadOnly();
    public IReadOnlyCollection<ExcursionStartHotel> StartHotels => _startHotels.AsReadOnly();

    private Excursion()
    {
    }

    public Excursion(ExcursionDetails details, DateTime createdAt)
    {
        Apply(details);
        Revision = 1;
        SetCreated(createdAt);
    }

    public void Update(ExcursionDetails details, DateTime updatedAt)
    {
        Apply(details);
        Revision = checked(Revision + 1);
        SetUpdated(updatedAt);
    }

    private void Apply(ExcursionDetails details)
    {
        if (details.CityId <= 0 || string.IsNullOrWhiteSpace(details.Name)
            || details.Name.Trim().Length > NameLength || details.NameEn?.Trim().Length > NameLength
            || details.Code?.Trim().Length > CodeLength || details.MeetingPoint?.Trim().Length > PlaceLength
            || details.EndPoint?.Trim().Length > PlaceLength || details.Description?.Trim().Length > DescriptionLength
            || !ServiceTimeInterval.IsValid(details.TimeFrom, details.TimeTo, details.EndDayOffset))
            throw new DomainException("Invalid excursion details.");

        if (!ExcursionDetails.ValidIds(details.TransportIds) || !ExcursionDetails.ValidIds(details.StartHotelIds)
            || (!details.AllowsWithoutTransport && details.TransportIds.Length == 0))
            throw new DomainException("Invalid excursion transport or pickup options.");

        CityId = details.CityId;
        Name = details.Name.Trim();
        NameEn = Optional(details.NameEn);
        Code = Optional(details.Code)?.ToUpperInvariant();
        MeetingPoint = Optional(details.MeetingPoint);
        EndPoint = Optional(details.EndPoint);
        Description = Optional(details.Description);
        TimeFrom = details.TimeFrom;
        TimeTo = details.TimeTo;
        EndDayOffset = details.EndDayOffset;
        AllowsWithoutTransport = details.AllowsWithoutTransport;
        IsDisabled = details.IsDisabled;

        var hotels = details.StartHotelIds.ToHashSet();
        _startHotels.RemoveAll(link => !hotels.Contains(link.HotelId));
        hotels.ExceptWith(_startHotels.Select(link => link.HotelId));
        foreach (var id in hotels)
            _startHotels.Add(new ExcursionStartHotel(id));

        var transports = details.TransportIds.ToHashSet();
        _transports.RemoveAll(link => !transports.Contains(link.TransportId));
        transports.ExceptWith(_transports.Select(link => link.TransportId));
        foreach (var id in transports)
            _transports.Add(new ExcursionTransport(id));
    }

    private static string Optional(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
