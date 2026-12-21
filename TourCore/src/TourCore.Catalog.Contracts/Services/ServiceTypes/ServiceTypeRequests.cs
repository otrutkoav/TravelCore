namespace TourCore.Contracts.Services.ServiceTypes;
public class CreateServiceTypeRequest
{
    public string Name { get; set; }
    public string NameEn { get; set; }
    public string Code { get; set; }
    public bool IsDuration { get; set; }
    /// <summary>Совместимый признак маршрутности.</summary>
    public bool? IsRoute { get; set; }
    /// <summary>Режим точек. Для пользовательских классов разрешены None и Explicit.</summary>
    public RoutePointMode? RoutePointMode { get; set; }
}
public sealed class UpdateServiceTypeRequest : CreateServiceTypeRequest
{
    public long Revision { get; set; }
}
