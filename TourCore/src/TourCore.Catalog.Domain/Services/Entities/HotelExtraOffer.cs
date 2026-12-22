using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Hotels.Entities;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed class HotelExtraOffer : AuditableEntity
{
    public const int DescriptionLength = 2000;
    public int HotelId
    {
        get; private set;
    }
    public Hotel Hotel
    {
        get; private set;
    }
    public int ExtraTypeId
    {
        get; private set;
    }
    public HotelExtraType ExtraType
    {
        get; private set;
    }
    public string Description
    {
        get; private set;
    }
    public bool IsDisabled
    {
        get; private set;
    }
    public long Revision
    {
        get; private set;
    }

    private HotelExtraOffer()
    {
    }

    public HotelExtraOffer(Hotel hotel, HotelExtraType type, string description, bool disabled, DateTime now)
    {
        if (hotel == null || type == null || type.IsDisabled)
            throw new DomainException("Expected a hotel and an active extra type.");

        HotelId = hotel.Id;
        Hotel = hotel;
        ExtraTypeId = type.Id;
        ExtraType = type;
        Apply(description, disabled);
        Revision = 1;
        SetCreated(now);
    }

    public void Update(string description, bool disabled, DateTime now)
    {
        if (!disabled && ExtraType.IsDisabled)
            throw new DomainException("Cannot enable an offer of an archived type.");

        Apply(description, disabled);
        Revision = checked(Revision + 1);
        SetUpdated(now);
    }

    private void Apply(string description, bool disabled)
    {
        if (description?.Trim().Length > DescriptionLength)
            throw new DomainException("Hotel extra description too long.");

        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsDisabled = disabled;
    }
}
