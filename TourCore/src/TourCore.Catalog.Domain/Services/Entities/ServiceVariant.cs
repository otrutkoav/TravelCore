using TourCore.Domain.Services.Enums;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed record VariantChoice(int ParameterId, int ValueId);

public sealed class ServiceVariant : Entity
{
    private readonly List<ServiceVariantValue> _values = [];

    public int ServiceItemId { get; private set; }
    public bool IsDisabled { get; private set; }
    public InsuranceCoverageProfile Coverage { get; private set; }
    public IReadOnlyCollection<ServiceVariantValue> Values => _values.AsReadOnly();

    private ServiceVariant()
    {
    }

    internal ServiceVariant(IEnumerable<VariantChoice> choices)
    {
        foreach (var choice in choices)
            _values.Add(new ServiceVariantValue(choice));
    }

    public VariantChoice[] Choices()
    {
        return _values.Select(v => new VariantChoice(v.ParameterId, v.ValueId)).ToArray();
    }

    public static bool Accepts(ServiceType type, IReadOnlyCollection<VariantChoice> choices)
    {
        if (type.StorageKind != ServiceStorageKind.ServiceItems || choices == null)
            return false;

        var parameters = type.Parameters.Where(x => !x.IsDisabled).ToDictionary(x => x.Id);
        var selected = new HashSet<int>();
        foreach (var choice in choices)
        {
            if (choice == null || choice.ParameterId <= 0 || choice.ValueId <= 0
                || !selected.Add(choice.ParameterId)
                || !parameters.TryGetValue(choice.ParameterId, out var parameter)
                || !parameter.Values.Any(v => v.Id == choice.ValueId && !v.IsDisabled))
                return false;
        }
        return parameters.Values.All(x => !x.IsRequired || selected.Contains(x.Id));
    }

    internal void SetCoverage(CoverageDetails details)
    {
        var profile = Coverage ?? new InsuranceCoverageProfile();
        profile.Apply(details);
        Coverage = profile;
    }

    internal void SetDisabled(bool disabled)
    {
        IsDisabled = disabled;
    }
}

public sealed class ServiceVariantValue
{
    public int VariantId { get; private set; }
    public int ParameterId { get; private set; }
    public int ValueId { get; private set; }

    private ServiceVariantValue()
    {
    }

    internal ServiceVariantValue(VariantChoice choice)
    {
        ParameterId = choice.ParameterId;
        ValueId = choice.ValueId;
    }
}
