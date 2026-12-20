using System;
using TourCore.Shared.Primitives;
using TourCore.Domain.Common.Exceptions;

namespace TourCore.Domain.Geography.Entities
{
    /// <summary>
    /// Пользовательская геоточка в городе.
    /// </summary>
    public class GeoPoint : AuditableEntity
    {
        public int ClassId { get; protected set; }
        public virtual GeoPointClass Class { get; protected set; }

        public int CityId { get; protected set; }
        public virtual City City { get; protected set; }

        public long Revision { get; protected set; }
        public string Name { get; protected set; }
        public string NameEn { get; protected set; }

        protected GeoPoint()
        {
        }

        public GeoPoint(
            int classId,
            int cityId,
            string name,
            DateTime createdAt,
            string nameEn = null)
        {
            SetClassId(classId);
            SetCityId(cityId);
            SetName(name);
            SetNameEn(nameEn);

            Revision = 1;
            SetCreated(createdAt);
        }

        public void Update(
            int classId,
            int cityId,
            string name,
            DateTime updatedAt,
            string nameEn = null)
        {
            SetClassId(classId);
            SetCityId(cityId);
            SetName(name);
            SetNameEn(nameEn);

            Revision = checked(Revision + 1);
            SetUpdated(updatedAt);
        }

        private void SetClassId(int value)
        {
            if (value <= 0)
                throw new DomainException("Geo point class id must be greater than zero.");

            ClassId = value;
        }

        private void SetCityId(int value)
        {
            if (value <= 0)
                throw new DomainException("Geo point city id must be greater than zero.");

            CityId = value;
        }

        private void SetName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Geo point name is required.");

            value = value.Trim();

            if (value.Length > 255)
                throw new DomainException("Geo point name must be 255 characters or less.");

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

            if (value.Length > 255)
                throw new DomainException("Geo point name (EN) must be 255 characters or less.");

            NameEn = value;
        }
    }
}
