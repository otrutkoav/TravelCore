namespace TourCore.Contracts.Avia.AirClasses;

public class CreateAirClassRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string Group { get; set; }
    public int SortOrder { get; set; }
}

public sealed class UpdateAirClassRequest : CreateAirClassRequest
{
    public long Revision { get; set; }
}
