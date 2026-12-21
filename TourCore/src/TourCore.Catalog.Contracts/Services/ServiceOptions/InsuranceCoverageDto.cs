namespace TourCore.Contracts.Services.ServiceOptions;

/// <summary>Условия страхования для одного варианта.</summary>
public sealed class InsuranceCoverageDto
{
    /// <summary>Название программы.</summary>
    public string Program { get; set; }

    /// <summary>Территория действия полиса.</summary>
    public string Territory { get; set; }

    /// <summary>Покрываемые риски.</summary>
    public string[] Risks { get; set; }

    /// <summary>Фиксированная страховая сумма, если задана.</summary>
    public decimal? InsuredAmount { get; set; }

    /// <summary>Денежная франшиза. Ноль означает отсутствие франшизы.</summary>
    public decimal? Deductible { get; set; }

    /// <summary>Валюта суммы и франшизы из справочника валют.</summary>
    public int? RateId { get; set; }
}

/// <summary>Полная замена профиля с проверкой ревизии услуги.</summary>
public sealed class SaveInsuranceCoverageRequest
{
    /// <summary>Ожидаемая ревизия услуги.</summary>
    public long Revision { get; set; }

    /// <summary>Программа и условия.</summary>
    public InsuranceCoverageDto Coverage { get; set; }
}
