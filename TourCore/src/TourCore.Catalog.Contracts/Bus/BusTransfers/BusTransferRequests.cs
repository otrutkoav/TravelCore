namespace TourCore.Contracts.Bus.BusTransfers;

public class CreateBusTransferRequest
{
    public string Name { get; set; }
    public int CountryFromId { get; set; }
    public int CityFromId { get; set; }
    public int CountryToId { get; set; }
    public int CityToId { get; set; }
}

public sealed class UpdateBusTransferRequest : CreateBusTransferRequest
{
    public long Revision { get; set; }
}
