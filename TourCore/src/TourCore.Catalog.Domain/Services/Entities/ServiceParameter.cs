using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed record ParameterDefinition(
    int Id, string Code, string Name, string NameEn, int SortOrder, bool IsDisabled,
    bool IsRequired, IReadOnlyCollection<ParameterValueDefinition> Values);

public sealed record ParameterValueDefinition(
    int Id, string Code, string Name, string NameEn, int SortOrder, bool IsDisabled);

public sealed class ServiceParameter : Entity
{
    private readonly List<ServiceParameterValue> _values = [];

    public int ServiceTypeId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string NameEn { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsRequired { get; private set; }
    public bool IsDisabled { get; private set; }
    public IReadOnlyCollection<ServiceParameterValue> Values => _values.AsReadOnly();

    private ServiceParameter()
    {
    }

    internal ServiceParameter(ParameterDefinition definition)
    {
        Apply(definition);
    }

    public static bool CanApply(
        IReadOnlyCollection<ServiceParameter> existing,
        IReadOnlyCollection<ParameterDefinition> definitions)
    {
        if (definitions == null || definitions.Any(x => x == null || x.Values == null)
            || !ValidSet(existing.Select(x => x.Id), definitions.Select(x => x.Id), definitions.Select(x => x.Code)))
            return false;

        var byId = existing.ToDictionary(x => x.Id);
        foreach (var parameter in definitions)
        {
            var values = parameter.Id == 0 ? [] : byId[parameter.Id].Values;
            var codes = values.ToDictionary(v => v.Id, v => v.Code);
            if (parameter.Id != 0 && byId[parameter.Id].Code != parameter.Code.Trim().ToUpperInvariant())
                return false;
            if (!ValidName(parameter.Name, parameter.NameEn)
                || parameter.Values.Any(v => v == null || !ValidName(v.Name, v.NameEn))
                || !ValidSet(values.Select(v => v.Id), parameter.Values.Select(v => v.Id), parameter.Values.Select(v => v.Code))
                || parameter.Values.Any(v => v.Id != 0 && codes[v.Id] != v.Code.Trim().ToUpperInvariant())
                || (!parameter.IsDisabled && parameter.IsRequired && !parameter.Values.Any(v => !v.IsDisabled)))
                return false;
        }
        return true;
    }

    private static bool ValidName(string name, string nameEn)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= ServiceItem.NameLength
            && !(nameEn?.Trim().Length > ServiceItem.NameLength);
    }

    private static bool ValidSet(IEnumerable<int> existing, IEnumerable<int> ids, IEnumerable<string> codes)
    {
        var retained = ids.Where(id => id != 0).ToArray();
        var seen = new HashSet<string>();
        return retained.Distinct().Count() == retained.Length && retained.ToHashSet().SetEquals(existing)
            && codes.All(code => !string.IsNullOrWhiteSpace(code) && code.Trim().Length <= ServiceItem.CodeLength
                && seen.Add(code.Trim().ToUpperInvariant()));
    }

    internal void Apply(ParameterDefinition definition)
    {
        Code = definition.Code.Trim().ToUpperInvariant();
        Name = definition.Name.Trim();
        NameEn = string.IsNullOrWhiteSpace(definition.NameEn) ? null : definition.NameEn.Trim();
        IsDisabled = definition.IsDisabled;
        IsRequired = definition.IsRequired;
        SortOrder = definition.SortOrder;

        var existing = _values.ToDictionary(x => x.Id);
        foreach (var value in definition.Values)
        {
            if (value.Id == 0)
                _values.Add(new ServiceParameterValue(value));
            else
                existing[value.Id].Apply(value);
        }
    }
}

public sealed class ServiceParameterValue : Entity
{
    public int ParameterId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string NameEn { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsDisabled { get; private set; }

    private ServiceParameterValue()
    {
    }

    internal ServiceParameterValue(ParameterValueDefinition value)
    {
        Apply(value);
    }

    internal void Apply(ParameterValueDefinition value)
    {
        Code = value.Code.Trim().ToUpperInvariant();
        Name = value.Name.Trim();
        NameEn = string.IsNullOrWhiteSpace(value.NameEn) ? null : value.NameEn.Trim();
        SortOrder = value.SortOrder;
        IsDisabled = value.IsDisabled;
    }
}
