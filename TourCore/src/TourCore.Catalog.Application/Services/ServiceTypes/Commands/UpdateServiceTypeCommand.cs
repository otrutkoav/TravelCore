namespace TourCore.Application.Services.ServiceTypes.Commands
{
    public class UpdateServiceTypeCommand
    {
        public int Id { get; set; }
        public long ExpectedRevision { get; set; }

        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Code { get; set; }
        public bool IsDuration { get; set; }
        /// <summary>Совместимый признак маршрутности.</summary>
        public bool? IsRoute { get; set; }
        /// <summary>Режим точек. Для пользовательских классов разрешены None и Explicit.</summary>
        public TourCore.Contracts.Services.ServiceTypes.RoutePointMode? RoutePointMode { get; set; }
    }
}
