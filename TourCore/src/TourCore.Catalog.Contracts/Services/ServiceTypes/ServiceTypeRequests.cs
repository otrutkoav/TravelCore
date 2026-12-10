namespace TourCore.Contracts.Services.ServiceTypes;
public class CreateServiceTypeRequest
{
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string Code { get; set; }
    public bool IsDuration { get; set; }
    public bool IsRoute { get; set; }
}
public sealed class UpdateServiceTypeRequest : CreateServiceTypeRequest
{
    public long Revision { get; set; }
}
