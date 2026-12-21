namespace TourCore.Contracts.Services.ServiceTypes;

/// <summary>Способ хранения конкретных услуг класса.</summary>
public enum ServiceStorageKind
{
    /// <summary>Модель базовой услуги ещё не определена.</summary>
    Pending = 0,
    /// <summary>Собственный справочник.</summary>
    Specialized = 1,
    /// <summary>Общий справочник услуг.</summary>
    ServiceItems = 2
}

/// <summary>Правило получения точек маршрута.</summary>
public enum RoutePointMode
{
    /// <summary>Вне маршрута.</summary>
    None = 0,
    /// <summary>Точки определяет специализированный справочник.</summary>
    Automatic = 1,
    /// <summary>Явные пары точек.</summary>
    Explicit = 2,
    /// <summary>Маршрутный базовый класс без настроенного алгоритма.</summary>
    Pending = 3
}
