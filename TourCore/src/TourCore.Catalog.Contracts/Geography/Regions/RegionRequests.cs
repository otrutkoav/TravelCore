namespace TourCore.Contracts.Geography.Regions;

public class CreateRegionRequest
{
    public int CountryId { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string Code { get; set; }
    public int SortOrder { get; set; }
}

public sealed class UpdateRegionRequest : CreateRegionRequest
{
    public long Revision { get; set; }
}
