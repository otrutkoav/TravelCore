namespace TourCore.Contracts.Avia.Airports;

public class CreateAirportRequest
{
    public int CityId { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string IcaoCode { get; set; }
    public string LetterCode { get; set; }
}

public sealed class UpdateAirportRequest : CreateAirportRequest
{
    public long Revision { get; set; }
}
