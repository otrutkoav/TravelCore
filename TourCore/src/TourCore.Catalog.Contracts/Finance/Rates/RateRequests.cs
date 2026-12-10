namespace TourCore.Contracts.Finance.Rates;
public class CreateRateRequest
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string IsoCode { get; set; }
    public bool IsMain { get; set; }
    public bool IsNational { get; set; }
    public bool ShowInSearch { get; set; }
    public byte[] Symbol { get; set; }
}
public sealed class UpdateRateRequest : CreateRateRequest
{
    public long Revision { get; set; }
}
