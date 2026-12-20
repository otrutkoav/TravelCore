using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations
{
    public class GeoPointConfiguration : IEntityTypeConfiguration<GeoPoint>
    {
        public void Configure(EntityTypeBuilder<GeoPoint> builder)
        {
            builder.ToTable("GeoPoints");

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

            builder.HasOne(x => x.Class)
                .WithMany()
                .HasForeignKey(x => x.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ClassId, x.CityId, x.Name })
                .IsUnique();
        }
    }
}
