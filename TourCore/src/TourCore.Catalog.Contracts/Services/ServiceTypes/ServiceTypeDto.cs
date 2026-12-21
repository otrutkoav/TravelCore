using System;

namespace TourCore.Contracts.Services.ServiceTypes
{
    /// <summary>Полные данные типа услуги.</summary>
    public class ServiceTypeDto
    {
        public int Id { get; set; }
        public long Revision { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Code { get; set; }
        public bool IsDuration { get; set; }
        /// <summary>Системный класс с защищёнными настройками.</summary>
        public bool IsSystem { get; set; }
        /// <summary>Способ хранения конкретных услуг.</summary>
        public ServiceStorageKind StorageKind { get; set; }
        /// <summary>Источник геоточек.</summary>
        public RoutePointMode RoutePointMode { get; set; }
        /// <summary>Участие в маршруте для совместимости с прежними клиентами.</summary>
        public bool IsRoute { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
