namespace TourCore.Application.Services.HotelExtras.Commands;

/// <summary>Вид дополнительной услуги отеля. Редактируемые поля.</summary>
public sealed class HotelExtraTypeFields
{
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

    /// <summary>Код.</summary>
    public string Code
    {
        get; set;
    }

    /// <summary>В архиве.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

/// <summary>Вид дополнительной услуги отеля. Создание записи.</summary>
/// <param name="Fields">Поля новой записи.</param>
public sealed record CreateHotelExtraTypeCommand(HotelExtraTypeFields Fields);

/// <summary>Вид дополнительной услуги отеля. Обновление записи.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия.</param>
/// <param name="Fields">Новые значения полей.</param>
public sealed record UpdateHotelExtraTypeCommand(int Id, long ExpectedRevision, HotelExtraTypeFields Fields);

/// <summary>Предложение дополнительной услуги отеля. Редактируемые поля.</summary>
public sealed class HotelExtraOfferFields
{
    /// <summary>Отель.</summary>
    public int HotelId
    {
        get; set;
    }

    /// <summary>Вид услуги.</summary>
    public int ExtraTypeId
    {
        get; set;
    }

    /// <summary>Описание предложения.</summary>
    public string Description
    {
        get; set;
    }

    /// <summary>В архиве.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

/// <summary>Предложение дополнительной услуги отеля. Создание записи.</summary>
/// <param name="Fields">Поля новой записи.</param>
public sealed record CreateHotelExtraOfferCommand(HotelExtraOfferFields Fields);

/// <summary>Предложение дополнительной услуги отеля. Обновление записи.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия.</param>
/// <param name="Fields">Новые значения полей.</param>
public sealed record UpdateHotelExtraOfferCommand(int Id, long ExpectedRevision, HotelExtraOfferFields Fields);
