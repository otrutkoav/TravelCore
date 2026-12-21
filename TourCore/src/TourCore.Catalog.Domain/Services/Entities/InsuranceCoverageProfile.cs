using TourCore.Domain.Common.Exceptions;

namespace TourCore.Domain.Services.Entities;

public sealed record CoverageDetails(
    string Program, string Territory, string[] Risks, decimal? InsuredAmount, decimal? Deductible, int? RateId)
{
    public bool HasValidRisks()
    {
        return Risks is { Length: > 0 }
            && Risks.All(x => !string.IsNullOrWhiteSpace(x) && x.Trim().Length <= 200)
            && Risks.Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == Risks.Length;
    }

    public bool HasValidAmounts()
    {
        return InsuredAmount is null or > 0
            && Deductible is null or >= 0
            && !(Deductible > InsuredAmount)
            && ValidPrecision(InsuredAmount) && ValidPrecision(Deductible)
            && RateId is null or > 0
            && RateId.HasValue == (InsuredAmount.HasValue || Deductible.HasValue);
    }

    private static bool ValidPrecision(decimal? value)
    {
        return value == null || value < 10_000_000_000_000m && decimal.Round(value.Value, 2) == value;
    }
}

public sealed class InsuranceCoverageProfile
{
    public int VariantId { get; private set; }
    public string Program { get; private set; }
    public string Territory { get; private set; }
    public string[] Risks { get; private set; }
    public decimal? InsuredAmount { get; private set; }
    public decimal? Deductible { get; private set; }
    public int? RateId { get; private set; }

    internal InsuranceCoverageProfile()
    {
    }

    internal void Apply(CoverageDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.Program) || details.Program.Trim().Length > 200
            || string.IsNullOrWhiteSpace(details.Territory) || details.Territory.Trim().Length > 500
            || !details.HasValidRisks() || !details.HasValidAmounts())
            throw new DomainException("Invalid insurance coverage.");

        Program = details.Program.Trim();
        Territory = details.Territory.Trim();
        Risks = details.Risks.Select(x => x.Trim()).ToArray();
        InsuredAmount = details.InsuredAmount;
        Deductible = details.Deductible;
        RateId = details.RateId;
    }
}
