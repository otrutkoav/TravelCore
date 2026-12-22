namespace TourCore.Contracts.Services.HotelExtras;

/// <summary>Вид дополнительной услуги отеля.</summary>
public sealed class HotelExtraTypeDto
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
    public bool IsDisabled
    {
        get; set;
    }
}

/// <summary>Вид дополнительной услуги отеля. Создание.</summary>
public sealed class CreateHotelExtraTypeRequest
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

/// <summary>Вид дополнительной услуги отеля. Изменение.</summary>
public sealed class UpdateHotelExtraTypeRequest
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

    /// <summary>Прочитанная ревизия.</summary>
    public long Revision
    {
        get; set;
    }
}
