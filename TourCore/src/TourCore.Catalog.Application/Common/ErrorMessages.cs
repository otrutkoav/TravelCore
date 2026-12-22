namespace TourCore.Application.Common.Errors
{
    public static class ErrorMessages
    {
        public const string HotelExtraTypeNotFound = "Вид дополнительной услуги отеля не найден.";
        public const string HotelExtraOfferNotFound = "Дополнительная услуга отеля не найдена.";
        public const string HotelExtraTypeRevisionConflict = "Вид услуги изменён другим сотрудником. Обновите карточку.";
        public const string HotelExtraOfferRevisionConflict = "Предложение отеля изменено другим сотрудником. Обновите карточку.";
        public const string HotelExtraTypeDisabled = "Вид услуги в архиве. Сначала восстановите его.";
        public const string HotelExtraOfferIdentity = "Для смены отеля или вида услуги создайте отдельное предложение.";
        public const string HotelExtraTypeCodeExists = "Вид услуги с таким кодом уже есть. Проверьте также архив.";
        public const string HotelExtraOfferExists = "У этого отеля уже есть такая услуга. Проверьте также архив.";

        public const string InsuranceInvalidRisks = "Укажите хотя бы один риск. Названия до 200 символов, без повторов.";
        public const string InsuranceInvalidAmounts = "Проверьте валюту и суммы. Страховая сумма должна быть положительной, франшиза от нуля до страховой суммы. Допустимо до двух знаков после запятой.";
        public const string VisaDocumentNotFound = "Визовый документ не найден.";
        public const string VisaDeadlineNotFound = "Запись календаря подачи не найдена.";
        public const string VisaDocumentRevisionConflict = "Документ изменён другим сотрудником. Обновите карточку.";
        public const string VisaDeadlineRevisionConflict = "Срок подачи изменён другим сотрудником. Обновите запись.";
        public const string VisaDeadlineExists = "Для этой визы, города и даты приезда уже есть запись. Проверьте также архив.";
        public const string VisaInvalidCountries = "Укажите существующие страны без повторов.";
        public const string VisaCountryInUse = "У визы есть календарь подачи. Для другой страны создайте отдельную визу.";
        public const string VisaInvalidService = "Выберите визовую услугу для страны.";
        public const string VisaInvalidSubmission = "Крайний срок подачи не может быть позже даты приезда.";
        public const string VisaCountryRequired = "Выберите страну оформления визы без города и интервала времени.";

        public const string ServiceParametersInvalid = "Проверьте названия, уникальность кодов и состав параметров. У обязательного параметра должно быть хотя бы одно активное значение.";
        public const string ServiceParametersInUse = "Изменение нарушит действующие варианты. Сначала замените или отключите их. Первые ID вариантов";
        public const string ServiceVariantInvalid = "Выберите по одному допустимому значению всех обязательных параметров. Повторы и архивные значения недоступны.";
        public const string ServiceVariantDisabled = "Это сочетание уже есть в архиве. Восстановите вариант явно.";
        public const string ServiceVariantNotFound = "Вариант услуги не найден.";
        public const string ServiceItemDisabled = "Услуга в архиве. Сначала восстановите её.";

        public const string ServiceItemNotFound = "Услуга не найдена.";
        public const string ServiceItemRevisionConflict = "Услуга изменена другим пользователем.";
        public const string ServiceItemCodeExists = "В этом классе уже есть услуга с таким кодом.";
        public const string ServiceItemInvalidClass = "Выберите общий класс услуг. Изменить класс существующей услуги нельзя.";
        public const string ServiceItemCityMismatch = "Город не относится к выбранной стране.";
        public const string ServiceItemInvalidInterval = "Укажите оба времени и смещение дня окончания. Для перехода через полночь выберите следующий день.";
        public const string ExcursionNotFound = "Экскурсия не найдена.";
        public const string ExcursionRevisionConflict = "Экскурсия изменена другим пользователем.";
        public const string ExcursionCodeExists = "Экскурсия с таким кодом уже существует.";
        public const string ExcursionInvalidLinks = "Передайте список положительных идентификаторов без повторов.";
        public const string ExcursionTransportRequired = "Выберите транспорт или разрешите проведение без транспорта.";

        public const string PartnerNotFound = "Партнёр не найден.";
        public const string PartnerGroupNotFound = "Группа партнёров не найдена.";
        public const string PartnerGroupDisabled = "Нельзя назначить архивную группу.";
        public const string PartnerRevisionConflict = "Карточка партнёра изменена другим пользователем.";
        public const string PartnerGroupRevisionConflict = "Группа партнёров изменена другим пользователем.";
        public const string PartnerCodeExists = "Партнёр с таким кодом уже существует.";
        public const string PartnerRolesInvalid = "Укажите поддерживаемые роли без повторений.";

        // ============================================================
        // Общие сообщения (используются во всем API)
        // ============================================================
        public const string ValidationError = "Ошибка валидации.";
        public const string InternalError = "Внутренняя ошибка сервера.";

        // ============================================================
        // Сообщения по сущностям (business errors)
        // Используются в handlers при выбрасывании исключений
        // ============================================================

        // Country
        public const string CountryNotFound = "Страна не найдена.";
        public const string CountryCodeExists = "Страна с таким кодом уже существует.";
        public const string CountryIsoCode2Exists = "Страна с таким ISO2 кодом уже существует.";
        public const string CountryIsoCode3Exists = "Страна с таким ISO3 кодом уже существует.";
        public const string CountryRevisionConflict =
            "Страна уже изменена другим пользователем. Обновите данные и повторите попытку.";

        // City
        public const string CityNotFound = "Город не найден.";
        public const string CityCodeExists = "Город с таким кодом уже существует.";
        public const string CityRevisionConflict =
            "Город уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string RegionNotFound = "Регион не найден.";
        public const string RegionCountryMismatch = "Регион не принадлежит выбранной стране.";

        // Region
        public const string RegionCodeExists = "Регион с таким кодом уже существует.";
        public const string RegionRevisionConflict =
            "Регион уже изменён другим пользователем. Обновите данные и повторите попытку.";

        public const string GeoPointClassNotFound = "Класс геоточек не найден.";
        public const string GeoPointClassNameExists = "Класс геоточек с таким названием уже существует.";
        public const string GeoPointClassRevisionConflict = "Класс геоточек уже изменён. Загрузите актуальную запись.";
        public const string GeoPointClassInUse = "Класс используется геоточками. Перенесите их в другой класс перед удалением.";
        public const string GeoPointNotFound = "Геоточка не найдена.";
        public const string GeoPointNameExists = "В этом городе уже есть геоточка с таким названием и классом.";
        public const string GeoPointRevisionConflict = "Геоточка уже изменена. Загрузите актуальную запись.";

        // Resort
        public const string ResortNotFound = "Курорт не найден.";
        public const string ResortNameExists = "Курорт с таким названием уже существует.";
        public const string ResortRevisionConflict =
            "Курорт уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // Отель
        public const string HotelNotFound = "Отель не найден.";
        public const string HotelCodeExists = "Отель с таким кодом уже существует.";
        public const string HotelRevisionConflict =
            "Отель уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // MealType
        public const string MealTypeNotFound = "Тип питания не найден.";
        public const string MealTypeCodeExists = "Тип питания с таким кодом уже существует.";
        public const string MealTypeGlobalCodeExists = "Тип питания с таким глобальным кодом уже существует.";
        public const string MealTypeRevisionConflict = "Тип питания уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // RoomCategory
        public const string RoomCategoryNotFound = "Категория номера не найдена.";
        public const string RoomCategoryCodeExists = "Категория номера с таким кодом уже существует.";
        public const string RoomCategoryRevisionConflict = "Категория номера уже изменена другим пользователем. Обновите данные и повторите попытку.";

        // RoomType
        public const string RoomTypeNotFound = "Тип номера не найден.";
        public const string RoomTypeCodeExists = "Тип номера с таким кодом уже существует.";
        public const string RoomTypeRevisionConflict = "Тип номера уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // Тип размещения
        public const string AccommodationTypeNotFound = "Тип размещения не найден.";
        public const string AccommodationTypeCodeExists = "Тип размещения с таким кодом уже существует.";
        public const string AccommodationTypeRevisionConflict = "Тип размещения уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // HotelCategory
        public const string HotelCategoryNotFound = "Категория отеля не найдена.";
        public const string HotelCategoryNameExists = "Категория отеля с таким названием уже существует.";
        public const string HotelCategoryGlobalCodeExists = "Категория отеля с таким глобальным кодом уже существует.";
        public const string HotelCategoryRevisionConflict = "Категория отеля уже изменена другим пользователем. Обновите данные и повторите попытку.";

        // Rate
        public const string RateNotFound = "Валюта не найдена.";
        public const string RateCodeExists = "Валюта с таким кодом уже существует.";
        public const string RateIsoCodeExists = "Валюта с таким ISO кодом уже существует.";

        // RealCourse
        public const string RealCourseNotFound = "Курс валют не найден.";
        public const string RealCourseExists = "Курс для выбранной пары валют и периода уже существует.";
        public const string FromRateNotFound = "Исходная валюта не найдена.";
        public const string ToRateNotFound = "Целевая валюта не найдена.";

        // AirClass
        public const string AirClassNotFound = "Класс обслуживания не найден.";
        public const string AirClassCodeExists = "Класс обслуживания с таким кодом уже существует.";
        public const string AirClassRevisionConflict = "Класс обслуживания уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // Aircraft
        public const string AircraftNotFound = "Воздушное судно не найдено.";
        public const string AircraftCodeExists = "Воздушное судно с таким кодом уже существует.";
        public const string AircraftRevisionConflict = "Воздушное судно уже изменено другим пользователем. Обновите данные и повторите попытку.";

        // Airline
        public const string AirlineNotFound = "Авиакомпания не найдена.";
        public const string AirlineCodeExists = "Авиакомпания с таким кодом уже существует.";
        public const string AirlineIcaoCodeExists = "Авиакомпания с таким ICAO кодом уже существует.";
        public const string AirlineRevisionConflict = "Авиакомпания уже изменена другим пользователем. Обновите данные и повторите попытку.";

        // Airport
        public const string AirportNotFound = "Аэропорт не найден.";
        public const string AirportCodeExists = "Аэропорт с таким кодом уже существует.";
        public const string AirportIcaoCodeExists = "Аэропорт с таким ICAO кодом уже существует.";
        public const string AirportRevisionConflict = "Аэропорт уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // ============================================================
        // Общие сообщения для маршрутов (авиа, автобус и т.д.)
        // ============================================================
        public const string DepartureCityNotFound = "Город отправления не найден.";
        public const string ArrivalCityNotFound = "Город прибытия не найден.";
        public const string SameCities = "Город отправления и город прибытия должны отличаться.";

        // Charter
        public const string CharterNotFound = "Чартер не найден.";
        public const string CharterRevisionConflict = "Чартер уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string DepartureAirportNotFound = "Аэропорт отправления не найден.";
        public const string ArrivalAirportNotFound = "Аэропорт прибытия не найден.";

        // CharterSeason
        public const string CharterSeasonNotFound = "Сезон чартера не найден.";
        public const string CharterSeasonRevisionConflict = "Сезон чартера уже изменён другим пользователем. Обновите данные и повторите попытку.";

        // BusTransfer
        public const string BusTransferNotFound = "Автобусный переезд не найден.";
        public const string DepartureCountryNotFound = "Страна отправления не найдена.";
        public const string ArrivalCountryNotFound = "Страна прибытия не найдена.";
        public const string DepartureCityCountryMismatch = "Город отправления не принадлежит выбранной стране отправления.";
        public const string ArrivalCityCountryMismatch = "Город прибытия не принадлежит выбранной стране прибытия.";

        // BusTransferPoint
        public const string BusTransferPointNotFound = "Точка автобусного переезда не найдена.";

        // BusSchedule
        public const string BusScheduleNotFound = "Расписание автобусного переезда не найдено.";

        //  RailwayTransfer
        public const string RailwayTransferNotFound = "ЖД-переезд не найден.";

        // Расписание ЖД-переезда
        public const string TrainScheduleNotFound = "Расписание ЖД-переезда не найдено.";

        // Транспорт
        public const string TransportNotFound = "Транспорт не найден.";

        // Трансфер
        public const string TransferNotFound = "Трансфер не найден.";
        public const string TransferDirectionNotFound = "Направление трансфера не найдено.";

        // Рассадка
        public const string SeatingCellNotFound = "Ячейка схемы размещения не найдена.";
        public const string VehiclePlanNotFound = "Схема транспорта не найдена.";

        // Правило размещения
        public const string AccommodationPlacementRuleNotFound = "Правило размещения не найдено.";
        public const string AccommodationPlacementRuleAgeRangeNotFound = "Возрастной диапазон правила размещения не найден.";
        public const string AccommodationPlacementRuleRevisionConflict = "Правило размещения уже изменено другим пользователем. Обновите данные и повторите попытку.";

        // Автобусный транспорт
        public const string BusTransferRevisionConflict = "Автобусный переезд уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string BusTransferPointRevisionConflict = "Точка автобусного переезда уже изменена другим пользователем. Обновите данные и повторите попытку.";
        public const string BusScheduleRevisionConflict = "Расписание автобусного переезда уже изменено другим пользователем. Обновите данные и повторите попытку.";

        // Тип услуги
        public const string RateRevisionConflict = "Валюта уже изменена другим пользователем. Обновите данные и повторите попытку.";
        public const string RealCourseRevisionConflict = "Курс валют уже изменён другим пользователем. Обновите данные и повторите попытку.";

        public const string TransportRevisionConflict = "Транспорт уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string VehiclePlanRevisionConflict = "Схема транспорта уже изменена другим пользователем. Обновите данные и повторите попытку.";
        public const string SeatingCellRevisionConflict = "Ячейка схемы размещения уже изменена другим пользователем. Обновите данные и повторите попытку.";

        public const string TransferRevisionConflict = "Трансфер уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string TransferDirectionRevisionConflict = "Направление трансфера уже изменено другим пользователем. Обновите данные и повторите попытку.";

        public const string RailwayTransferRevisionConflict = "Железнодорожный переезд уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string TrainScheduleRevisionConflict = "Расписание железнодорожного переезда уже изменено другим пользователем. Обновите данные и повторите попытку.";

        public const string ServiceTypeProtected = "Базовый класс нельзя удалить или изменить его код, маршрутность и продолжительность.";
        public const string ServiceTypeInUse = "Класс используется в туре или справочнике услуг.";
        public const string ServiceTypeInvalidRouteMode = "Недопустимый режим геоточек или несовместимый признак маршрутности.";
        public const string ServiceTypeNotFound = "Тип услуги не найден.";
        public const string ServiceTypeRevisionConflict = "Тип услуги уже изменён другим пользователем. Обновите данные и повторите попытку.";
        public const string ServiceTypeCodeExists = "Тип услуги с таким кодом уже существует.";

    }
}
