namespace TourCore.Contracts.Services.Visas;

/// <summary>Визовый документ.</summary>
public sealed class VisaDocumentDto
{
    /// <summary>Идентификатор записи.</summary>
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

    /// <summary>Пояснение к документу.</summary>
    public string Description
    {
        get; set;
    }

    /// <summary>Страны назначения.</summary>
    public int[] CountryIds
    {
        get; set;
    }

    /// <summary>Архив.</summary>
    public bool IsDisabled
    {
        get; set;
    }

    /// <summary>Страны назначения.</summary>
    public string[] CountryNames
    {
        get; set;
    }
}

/// <summary>Визовый документ. Создание.</summary>
public sealed class CreateVisaDocumentRequest
{
    /// <summary>Название.</summary>
    public string Name
    {
        get; set;
    }

    /// <summary>Пояснение к документу.</summary>
    public string Description
    {
        get; set;
    }

    /// <summary>Страны назначения.</summary>
    public int[] CountryIds
    {
        get; set;
    }

    /// <summary>Архив.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

/// <summary>Визовый документ. Изменение.</summary>
public sealed class UpdateVisaDocumentRequest
{
    /// <summary>Название.</summary>
    public string Name
    {
        get; set;
    }

    /// <summary>Пояснение к документу.</summary>
    public string Description
    {
        get; set;
    }

    /// <summary>Страны назначения.</summary>
    public int[] CountryIds
    {
        get; set;
    }

    /// <summary>Архив.</summary>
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
