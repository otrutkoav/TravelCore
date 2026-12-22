namespace TourCore.Application.Services.Visas.Commands;

/// <summary>Визовый документ. Редактируемые поля.</summary>
public sealed class VisaDocumentFields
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

/// <summary>Визовый документ. Создание записи.</summary>
/// <param name="Fields">Поля новой записи.</param>
public sealed record CreateVisaDocumentCommand(VisaDocumentFields Fields);

/// <summary>Визовый документ. Обновление записи.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия.</param>
/// <param name="Fields">Новые значения полей.</param>
public sealed record UpdateVisaDocumentCommand(int Id, long ExpectedRevision, VisaDocumentFields Fields);

/// <summary>Срок подачи документов. Редактируемые поля.</summary>
public sealed class VisaDeadlineFields
{
    /// <summary>Визовая услуга.</summary>
    public int ServiceItemId
    {
        get; set;
    }

    /// <summary>Город подачи.</summary>
    public int CityId
    {
        get; set;
    }

    /// <summary>Дата приезда.</summary>
    public DateOnly ArrivalDate
    {
        get; set;
    }

    /// <summary>Последний день подачи включительно.</summary>
    public DateOnly SubmissionDate
    {
        get; set;
    }

    /// <summary>Архив.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

/// <summary>Срок подачи документов. Создание записи.</summary>
/// <param name="Fields">Поля новой записи.</param>
public sealed record CreateVisaDeadlineCommand(VisaDeadlineFields Fields);

/// <summary>Срок подачи документов. Обновление записи.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия.</param>
/// <param name="Fields">Новые значения полей.</param>
public sealed record UpdateVisaDeadlineCommand(int Id, long ExpectedRevision, VisaDeadlineFields Fields);
