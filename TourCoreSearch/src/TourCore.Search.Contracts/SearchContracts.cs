namespace TourCore.Search.Contracts;

/// <summary>Стандартная ошибка Search API.</summary>
public sealed class SearchErrorResponse
{
    /// <summary>Стабильный машинный код ошибки.</summary>
    public string Code { get; init; } = null!;
    /// <summary>Безопасное сообщение для клиента.</summary>
    public string Message { get; init; } = null!;
    /// <summary>Ошибки отдельных полей, если применимо.</summary>
    public IReadOnlyDictionary<string, string[]>? Details { get; init; }
    /// <summary>Идентификатор трассировки для сопоставления ответа с логами.</summary>
    public string TraceId { get; set; } = null!;
}

/// <summary>Справочники, необходимые публичной форме поиска.</summary>
public sealed class SearchFiltersResponse
{
    /// <summary>Города, разрешённые как точки отправления.</summary>
    public SearchFilterItem[] DepartureCities { get; init; } = [];
    /// <summary>Страны назначения.</summary>
    public SearchFilterItem[] Countries { get; init; } = [];
    /// <summary>Города выбранных стран. Пусто, пока страны не выбраны.</summary>
    public SearchFilterItem[] DestinationCities { get; init; } = [];
    /// <summary>Типы туров.</summary>
    public SearchFilterItem[] TourTypes { get; init; } = [];
    /// <summary>Опубликованные туры.</summary>
    public SearchFilterItem[] Tours { get; init; } = [];
}

/// <summary>Элемент публичного поискового справочника.</summary>
public sealed class SearchFilterItem
{
    public int Id { get; init; }
    public string Name { get; init; } = null!;
    public int? CountryId { get; init; }
    public int? ParentId { get; init; }
    public string? Code { get; init; }
}

/// <summary>Запрос поиска полностью рассчитанных предложений тура.</summary>
public sealed class TourSearchRequest
{
    /// <summary>Параметры отправления и поиска туров без маршрутных услуг.</summary>
    public DepartureFilter Departure { get; init; } = new();
    /// <summary>Страны и города назначения.</summary>
    public DestinationFilter Destination { get; init; } = new();
    /// <summary>Идентификаторы типов туров. Пустой массив означает все типы.</summary>
    public int[] TourTypeIds { get; init; } = [];
    /// <summary>Идентификаторы туров. Пустой массив означает все опубликованные туры.</summary>
    public int[] TourIds { get; init; } = [];
    /// <summary>Допустимые даты начала тура.</summary>
    public DateOnly[] StartDates { get; init; } = [];
    /// <summary>Допустимые продолжительности проживания в ночах.</summary>
    public int[] DurationsInNights { get; init; } = [];
    /// <summary>Состав туристов.</summary>
    public TouristParty Tourists { get; init; } = new();
    /// <summary>Номер страницы начиная с единицы.</summary>
    public int Page { get; init; } = 1;
    /// <summary>Размер страницы от 1 до 100.</summary>
    public int PageSize { get; init; } = 20;
}

public sealed class DepartureFilter
{
    /// <summary>Города отправления. Можно выбрать несколько.</summary>
    public int[] CityIds { get; init; } = [];
    /// <summary>Включить туры без авиаперелёта, ЖД и автобусного переезда.</summary>
    public bool IncludeToursWithoutRouteServices { get; init; }
}

public sealed class DestinationFilter
{
    /// <summary>Выбранные страны и отдельные ограничения по городам для каждой страны.</summary>
    public DestinationCountryFilter[] Countries { get; init; } = [];
}

public sealed class DestinationCountryFilter
{
    /// <summary>Страна назначения.</summary>
    public int CountryId { get; init; }
    /// <summary>Города этой страны. Пустой массив означает все города страны.</summary>
    public int[] CityIds { get; init; } = [];
}

public sealed class TouristParty
{
    /// <summary>Количество взрослых туристов от 18 лет.</summary>
    public int Adults { get; init; } = 2;
    /// <summary>Дети с возрастом в полных годах на дату начала тура.</summary>
    public ChildTourist[] Children { get; init; } = [];
}

public sealed class ChildTourist
{
    /// <summary>Возраст от 0 до 17 лет. Возраст меньше 2 лет считается младенческим.</summary>
    public int Age { get; init; }
}

/// <summary>Страница полностью рассчитанных предложений.</summary>
public sealed class TourSearchResponse
{
    /// <summary>Предложения текущей страницы.</summary>
    public SearchOffer[] Items { get; init; } = [];
    /// <summary>Номер текущей страницы.</summary>
    public int Page { get; init; }
    /// <summary>Запрошенный размер страницы.</summary>
    public int PageSize { get; init; }
    /// <summary>Общее количество найденных предложений до пагинации.</summary>
    public int TotalCount { get; init; }
}

/// <summary>Один рассчитанный вариант тура со всеми обязательными услугами.</summary>
public sealed class SearchOffer
{
    /// <summary>Непрозрачный стабильный идентификатор рассчитанного варианта.</summary>
    public string OfferId { get; init; } = null!;
    /// <summary>Шаблон тура и его типы.</summary>
    public SearchTour Tour { get; init; } = null!;
    /// <summary>Дата начала тура.</summary>
    public DateOnly StartDate { get; init; }
    /// <summary>Дата окончания тура.</summary>
    public DateOnly EndDate { get; init; }
    /// <summary>Продолжительность проживания в ночах.</summary>
    public int Nights { get; init; }
    /// <summary>Состав туристов, использованный при расчёте.</summary>
    public TouristSummary Tourists { get; init; } = null!;
    /// <summary>Страна и город основного проживания.</summary>
    public SearchDestination Destination { get; init; } = null!;
    /// <summary>Общая цена всех обязательных услуг.</summary>
    public Money Price { get; init; } = null!;
    /// <summary>Рассчитанные услуги в порядке их следования в туре.</summary>
    public SearchService[] Services { get; init; } = [];
}

/// <summary>Краткое описание найденного тура.</summary>
public sealed class SearchTour
{
    /// <summary>Идентификатор тура.</summary>
    public int Id { get; init; }
    /// <summary>Название тура.</summary>
    public string Name { get; init; } = null!;
    /// <summary>Назначенные типы тура.</summary>
    public NamedReference[] Types { get; init; } = [];
}

/// <summary>Состав туристов.</summary>
public sealed class TouristSummary
{
    /// <summary>Количество взрослых от 18 лет.</summary>
    public int Adults { get; init; }
    /// <summary>Дети и их возрастные категории.</summary>
    public ChildSummary[] Children { get; init; } = [];
}

/// <summary>Ребёнок в рассчитанном составе.</summary>
public sealed class ChildSummary
{
    /// <summary>Возраст в полных годах.</summary>
    public int Age { get; init; }
    /// <summary>Infant для возраста 0–1, Child для возраста 2–17.</summary>
    public string Category { get; init; } = null!;
}

/// <summary>Основное географическое назначение предложения.</summary>
public sealed class SearchDestination
{
    /// <summary>Страна назначения.</summary>
    public NamedReference Country { get; init; } = null!;
    /// <summary>Город назначения.</summary>
    public NamedReference City { get; init; } = null!;
}

/// <summary>Одна рассчитанная услуга тура.</summary>
public sealed class SearchService
{
    /// <summary>Идентификатор услуги внутри шаблона тура.</summary>
    public int TourServiceId { get; init; }
    /// <summary>Тип услуги.</summary>
    public ServiceTypeReference ServiceType { get; init; } = null!;
    /// <summary>Пользовательское название услуги в туре.</summary>
    public string Name { get; init; } = null!;
    /// <summary>Стоимость этой услуги.</summary>
    public Money Price { get; init; } = null!;
    /// <summary>Детали авиаперелёта; заполнены только для Flight.</summary>
    public FlightServiceDetails? Flight { get; init; }
    /// <summary>Детали проживания; заполнены только для Hotel.</summary>
    public HotelServiceDetails? Hotel { get; init; }
}

/// <summary>Тип услуги из Catalog.</summary>
public sealed class ServiceTypeReference
{
    /// <summary>Числовой идентификатор типа.</summary>
    public int Id { get; init; }
    /// <summary>Стабильный машинный код.</summary>
    public string Code { get; init; } = null!;
    /// <summary>Отображаемое название.</summary>
    public string Name { get; init; } = null!;
}

/// <summary>Один или несколько последовательных сегментов авиационной услуги.</summary>
public sealed class FlightServiceDetails
{
    /// <summary>Сегменты в порядке выполнения.</summary>
    public FlightSegmentDetails[] Segments { get; init; } = [];
}

/// <summary>Конкретный рассчитанный сегмент перелёта.</summary>
public sealed class FlightSegmentDetails
{
    /// <summary>Идентификатор Charter из Catalog.</summary>
    public int CharterId { get; init; }
    /// <summary>Номер рейса.</summary>
    public string FlightNumber { get; init; } = null!;
    /// <summary>Авиакомпания.</summary>
    public CodeReference Airline { get; init; } = null!;
    /// <summary>Страна, город и аэропорт вылета.</summary>
    public RoutePoint Departure { get; init; } = null!;
    /// <summary>Страна, город и аэропорт прилёта.</summary>
    public RoutePoint Arrival { get; init; } = null!;
}

/// <summary>Рассчитанный вариант проживания.</summary>
public sealed class HotelServiceDetails
{
    /// <summary>Идентификатор отеля.</summary>
    public int Id { get; init; }
    /// <summary>Код отеля.</summary>
    public string Code { get; init; } = null!;
    /// <summary>Название отеля.</summary>
    public string Name { get; init; } = null!;
    /// <summary>Страна расположения отеля.</summary>
    public NamedReference Country { get; init; } = null!;
    /// <summary>Город расположения отеля и его CountryId.</summary>
    public CityReference City { get; init; } = null!;
    /// <summary>Дата заезда.</summary>
    public DateOnly CheckIn { get; init; }
    /// <summary>Дата выезда.</summary>
    public DateOnly CheckOut { get; init; }
    /// <summary>Количество ночей.</summary>
    public int Nights { get; init; }
    /// <summary>Тип номера из применённого правила цены.</summary>
    public NamedReference? RoomType { get; init; }
    /// <summary>Категория номера из применённого правила цены.</summary>
    public NamedReference? RoomCategory { get; init; }
    /// <summary>Размещение из применённого правила цены.</summary>
    public NamedReference? Accommodation { get; init; }
    /// <summary>Включённое питание из применённого правила цены.</summary>
    public NamedReference? Meal { get; init; }
}

/// <summary>Географическая точка авиационного сегмента.</summary>
public sealed class RoutePoint
{
    /// <summary>Страна точки.</summary>
    public NamedReference Country { get; init; } = null!;
    /// <summary>Город точки и его CountryId.</summary>
    public CityReference City { get; init; } = null!;
    /// <summary>Аэропорт точки.</summary>
    public CodeReference Airport { get; init; } = null!;
}

/// <summary>Город с явной ссылкой на страну.</summary>
public sealed class CityReference
{
    /// <summary>Идентификатор города.</summary>
    public int Id { get; init; }
    /// <summary>Название города.</summary>
    public string Name { get; init; } = null!;
    /// <summary>Идентификатор страны города.</summary>
    public int CountryId { get; init; }
}

/// <summary>Справочное значение с ID и названием.</summary>
public class NamedReference
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; init; }
    /// <summary>Отображаемое название.</summary>
    public string Name { get; init; } = null!;
}

/// <summary>Справочное значение с кодом.</summary>
public sealed class CodeReference
{
    /// <summary>Идентификатор, если найден в Catalog.</summary>
    public int? Id { get; init; }
    /// <summary>Стабильный код.</summary>
    public string Code { get; init; } = null!;
    /// <summary>Отображаемое название.</summary>
    public string? Name { get; init; }
}

/// <summary>Денежная сумма и валюта.</summary>
public sealed class Money
{
    /// <summary>Сумма.</summary>
    public decimal Amount { get; init; }
    /// <summary>Идентификатор валюты в Catalog.</summary>
    public int CurrencyId { get; init; }
    /// <summary>Код валюты.</summary>
    public string? CurrencyCode { get; init; }
    /// <summary>Название валюты.</summary>
    public string? CurrencyName { get; init; }
}
