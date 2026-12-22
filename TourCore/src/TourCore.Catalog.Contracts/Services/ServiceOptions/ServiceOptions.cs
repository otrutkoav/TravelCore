namespace TourCore.Contracts.Services.ServiceOptions;

/// <summary>Замена параметров класса.</summary>
public sealed class SaveServiceParametersRequest
{
    /// <summary>Прочитанная ревизия класса.</summary>
    public long Revision
    {
        get; set;
    }

    /// <summary>Полный набор параметров с архивными значениями.</summary>
    public ServiceParameterDto[] Parameters
    {
        get; set;
    }
}

/// <summary>Полное определение параметров одного класса и его ревизия.</summary>
public sealed class ServiceParametersDto
{
    /// <summary>Ревизия класса.</summary>
    public long Revision
    {
        get; set;
    }
    /// <summary>Параметры, включая архивные записи.</summary>
    public ServiceParameterDto[] Parameters
    {
        get; set;
    }
}

/// <summary>Реквизиты значения. Для новой записи Id равен нулю.</summary>
public class ParameterValueDto
{
    /// <summary>Идентификатор записи.</summary>
    public int Id
    {
        get; set;
    }
    /// <summary>Код в пределах владельца.</summary>
    public string Code
    {
        get; set;
    }
    /// <summary>Название.</summary>
    public string Name
    {
        get; set;
    }
    /// <summary>Название на английском.</summary>
    public string NameEn
    {
        get; set;
    }
    /// <summary>Порядок показа.</summary>
    public int SortOrder
    {
        get; set;
    }
    /// <summary>Архивная запись.</summary>
    public bool IsDisabled
    {
        get; set;
    }
}

/// <summary>Определение параметра класса.</summary>
public sealed class ServiceParameterDto : ParameterValueDto
{
    /// <summary>Значение обязательно при выборе варианта.</summary>
    public bool IsRequired
    {
        get; set;
    }
    /// <summary>Все значения этого параметра.</summary>
    public ParameterValueDto[] Values
    {
        get; set;
    }
}

/// <summary>Выбор одного значения параметра.</summary>
/// <param name="ParameterId">Параметр класса.</param>
/// <param name="ValueId">Допустимое значение.</param>
public sealed record VariantValueDto(int ParameterId, int ValueId);

/// <summary>Поиск точного совпадения или создание варианта.</summary>
public sealed class ResolveVariantRequest
{
    /// <summary>Класс услуги.</summary>
    public int ServiceTypeId
    {
        get; set;
    }
    /// <summary>Ожидаемая ревизия услуги.</summary>
    public long Revision
    {
        get; set;
    }
    /// <summary>Полный набор выбранных значений, включая пустой набор для базового варианта.</summary>
    public VariantValueDto[] Values
    {
        get; set;
    }
}

/// <summary>Изменение состояния варианта без изменения комбинации.</summary>
public sealed class VariantStateRequest
{
    /// <summary>Класс услуги.</summary>
    public int ServiceTypeId
    {
        get; set;
    }
    /// <summary>Ожидаемая ревизия услуги.</summary>
    public long Revision
    {
        get; set;
    }
    /// <summary>Отключить или вернуть вариант в работу.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

/// <summary>Вариант услуги.</summary>
public sealed class ServiceVariantDto
{
    /// <summary>Профиль покрытия при наличии у варианта страховки.</summary>
    public InsuranceCoverageDto Coverage
    {
        get; set;
    }
    /// <summary>Стабильный идентификатор варианта.</summary>
    public int Id
    {
        get; set;
    }
    /// <summary>Идентификатор услуги.</summary>
    public int ServiceItemId
    {
        get; set;
    }
    /// <summary>Архивный вариант.</summary>
    public bool IsDisabled
    {
        get; set;
    }
    /// <summary>Значения параметров.</summary>
    public VariantValueDto[] Values
    {
        get; set;
    }
}

/// <summary>Результат операции над вариантом.</summary>
/// <param name="Revision">Текущая ревизия услуги.</param>
/// <param name="Variant">Найденный или изменённый вариант.</param>
public sealed record VariantResultDto(long Revision, ServiceVariantDto Variant);
