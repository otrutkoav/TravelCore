using System;

namespace TourCore.Contracts.Bus.BusTransferPoints;

public class CreateBusTransferPointRequest
{
    public int BusTransferId { get; set; }
    public int CountryFromId { get; set; }
    public int CityFromId { get; set; }
    public int CountryToId { get; set; }
    public int CityToId { get; set; }
    public DateTime? TimeFrom { get; set; }
    public DateTime? TimeTo { get; set; }
    public short? DayFrom { get; set; }
    public short? DayTo { get; set; }
}

public sealed class UpdateBusTransferPointRequest : CreateBusTransferPointRequest
{
    public long Revision { get; set; }
}
