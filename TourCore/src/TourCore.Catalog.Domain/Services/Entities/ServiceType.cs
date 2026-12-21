using System;
using TourCore.Shared.Primitives;
using TourCore.Domain.Common.Exceptions;
using TourCore.Domain.Services.Enums;

namespace TourCore.Domain.Services.Entities
{
    /// <summary>
    /// Тип услуги.
    /// Описывает вид услуги и его поведение в системе.
    /// </summary>
    public class ServiceType : AuditableEntity
    {
        private readonly List<ServiceParameter> _parameters = [];
        public IReadOnlyCollection<ServiceParameter> Parameters => _parameters.AsReadOnly();

        public void SetParameters(IReadOnlyCollection<ParameterDefinition> definitions, DateTime updatedAt)
        {
            if (StorageKind != ServiceStorageKind.ServiceItems || !ServiceParameter.CanApply(_parameters, definitions))
                throw new DomainException("Invalid service parameters.");

            var existing = _parameters.ToDictionary(x => x.Id);
            foreach (var definition in definitions)
            {
                if (definition.Id == 0)
                    _parameters.Add(new ServiceParameter(definition));
                else
                    existing[definition.Id].Apply(definition);
            }
            Revision = checked(Revision + 1);
            SetUpdated(updatedAt);
        }

        public long Revision { get; protected set; }
        public string Name { get; protected set; }
        public string NameEn { get; protected set; }
        public string Code { get; protected set; }
        public bool IsDuration { get; protected set; }
        public bool IsSystem { get; private set; }
        public ServiceStorageKind StorageKind { get; private set; } = ServiceStorageKind.ServiceItems;
        public RoutePointMode RoutePointMode { get; private set; }
        public bool IsRoute => RoutePointMode != RoutePointMode.None;

        protected ServiceType()
        {
        }

        public ServiceType(
            string name,
            DateTime createdAt,
            string code = null,
            string nameEn = null,
            bool isDuration = false,
            bool isRoute = false)
        {
            SetName(name);
            SetCode(code);
            SetNameEn(nameEn);
            SetIsDuration(isDuration);
            RoutePointMode = isRoute ? RoutePointMode.Explicit : RoutePointMode.None;

            Revision = 1;
            SetCreated(createdAt);
        }

        public bool AllowsSettings(string code, bool isDuration, bool isRoute)
        {
            var normalizedCode = string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();
            return !IsSystem || (Code == normalizedCode && IsDuration == isDuration && IsRoute == isRoute);
        }

        public void Update(
            string name,
            DateTime updatedAt,
            string code = null,
            string nameEn = null,
            bool isDuration = false,
            bool isRoute = false)
        {
            if (!AllowsSettings(code, isDuration, isRoute))
                throw new DomainException("System service type settings are protected.");

            SetName(name);
            SetCode(code);
            SetNameEn(nameEn);
            SetIsDuration(isDuration);
            if (!IsSystem)
                RoutePointMode = isRoute ? RoutePointMode.Explicit : RoutePointMode.None;

            SetUpdated(updatedAt);
            Revision = checked(Revision + 1);
        }

        private void SetName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Service type name is required.");

            value = value.Trim();

            if (value.Length > 50)
                throw new DomainException("Service type name must be 50 characters or less.");

            Name = value;
        }

        private void SetNameEn(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                NameEn = null;
                return;
            }

            value = value.Trim();

            if (value.Length > 50)
                throw new DomainException("Service type alternate name must be 50 characters or less.");

            NameEn = value;
        }

        private void SetCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Code = null;
                return;
            }

            value = value.Trim().ToUpperInvariant();

            if (value.Length > 10)
                throw new DomainException("Service type code must be 10 characters or less.");

            Code = value;
        }

        private void SetIsDuration(bool value)
        {
            IsDuration = value;
        }
    }
}
