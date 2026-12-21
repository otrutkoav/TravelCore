namespace TourCore.Domain.Services.Entities;

public sealed class ExcursionStartHotel
{
    public int ExcursionId { get; private set; }
    public int HotelId { get; private set; }

    internal ExcursionStartHotel(int hotelId)
    {
        HotelId = hotelId;
    }
}
