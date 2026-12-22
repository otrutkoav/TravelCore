namespace TourCore.Contracts.Services.HotelExtras;

/// <summary>Предложение дополнительной услуги отеля.</summary>
public sealed class HotelExtraOfferDto
{
    /// <summary>Идентификатор.</summary>
    public int Id
    {
        get; set;
    }

    /// <summary>Ревизия.</summary>
    public long Revision
    {
        get; set;
    }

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
    public bool IsDisabled
    {
        get; set;
    }

    /// <summary>Название отеля.</summary>
    public string HotelName
    {
        get; set;
    }

    /// <summary>Название вида.</summary>
    public string ExtraTypeName
    {
        get; set;
    }

    /// <summary>Действуют и предложение, и вид услуги.</summary>
    public bool IsAvailable
    {
        get; set;
    }
}

/// <summary>Предложение дополнительной услуги отеля. Создание.</summary>
public sealed class CreateHotelExtraOfferRequest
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

/// <summary>Предложение дополнительной услуги отеля. Изменение.</summary>
public sealed class UpdateHotelExtraOfferRequest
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

    /// <summary>Прочитанная ревизия.</summary>
    public long Revision
    {
        get; set;
    }
}
