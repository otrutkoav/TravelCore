using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Geography.Entities;
using TourCore.Shared.Primitives;

namespace TourCore.Domain.Services.Entities;

public sealed class VisaDocument : AuditableEntity
{
    private readonly List<Country> _countries = [];

    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsDisabled { get; private set; }
    public long Revision { get; private set; }
    public IReadOnlyCollection<Country> Countries => _countries.AsReadOnly();

    private VisaDocument()
    {
    }

    public VisaDocument(string name, string description, IReadOnlyCollection<Country> countries, bool disabled, DateTime now)
    {
        Apply(name, description, countries, disabled);
        Revision = 1;
        SetCreated(now);
    }

    public void Update(string name, string description, IReadOnlyCollection<Country> countries, bool disabled, DateTime now)
    {
        Apply(name, description, countries, disabled);
        Revision = checked(Revision + 1);
        SetUpdated(now);
    }

    private void Apply(string name, string description, IReadOnlyCollection<Country> countries, bool disabled)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 200 || description?.Trim().Length > 2000
            || countries == null || countries.DistinctBy(x => x.Id).Count() != countries.Count)
            throw new DomainException("Invalid visa document.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsDisabled = disabled;
        _countries.Clear();
        _countries.AddRange(countries);
    }
}
