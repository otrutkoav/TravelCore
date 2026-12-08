namespace TourCore.Contracts.Geography.Resorts;

public class CreateResortRequest
{
    public int CountryId { get; set; }
    public string Name { get; set; }
    public string NameEn { get; set; }
}

public sealed class UpdateResortRequest : CreateResortRequest
{
    public long Revision { get; set; }
}
