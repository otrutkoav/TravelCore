namespace TourCore.Contracts.Avia.Aircrafts;

public class CreateAircraftRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
}

public sealed class UpdateAircraftRequest : CreateAircraftRequest
{
    public long Revision { get; set; }
}
