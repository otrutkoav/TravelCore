namespace TourCore.Contracts.Railway.RailwayTransfers;

public class CreateRailwayTransferRequest
{
    public string Name { get; set; }
    public int CountryFromId { get; set; }
    public int CityFromId { get; set; }
    public int CountryToId { get; set; }
    public int CityToId { get; set; }
}

public sealed class UpdateRailwayTransferRequest : CreateRailwayTransferRequest
{
    public long Revision { get; set; }
}
