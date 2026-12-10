namespace TourCore.Contracts.Avia.Airlines;

public class CreateAirlineRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string IcaoCode { get; set; }
}

public sealed class UpdateAirlineRequest : CreateAirlineRequest
{
    public long Revision { get; set; }
}
