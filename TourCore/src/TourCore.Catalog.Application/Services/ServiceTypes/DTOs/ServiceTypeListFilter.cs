namespace TourCore.Application.Services.ServiceTypes.DTOs
{
    public class ServiceTypeListFilter
    {
        public string Search { get; set; }
        /// <summary>Только классы общего справочника услуг.</summary>
        public bool? UsesServiceItems { get; set; }
        public bool? IsDuration { get; set; }
        /// <summary>Базовые или пользовательские классы.</summary>
        public bool? IsSystem { get; set; }
        /// <summary>Участие в маршруте.</summary>
        public bool? IsRoute { get; set; }
    }
}
