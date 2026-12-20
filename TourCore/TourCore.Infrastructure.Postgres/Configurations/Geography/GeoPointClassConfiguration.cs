using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations
{
    public class GeoPointClassConfiguration : IEntityTypeConfiguration<GeoPointClass>
    {
        public void Configure(EntityTypeBuilder<GeoPointClass> builder)
        {
            builder.ToTable("GeoPointClasses");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Revision)
                .IsRequired()
                .IsConcurrencyToken()
                .HasDefaultValue(1L);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.NameEn)
                .IsRequired(false)
                .HasMaxLength(255);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }
    }
}
