namespace TourCore.Contracts.Transportation.Transports;
public class CreateTransportRequest
{
    public string Name { get; set; }
    public string NameEn { get; set; }
    public short? SeatsCount { get; set; }
    public int ShowOrder { get; set; }
}
public sealed class UpdateTransportRequest : CreateTransportRequest
{
    public long Revision { get; set; }
}
