using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations.Services
{
    public class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
    {
        public void Configure(EntityTypeBuilder<ServiceType> builder)
        {
            builder.ToTable("ServiceTypes", table =>
            {
                table.HasCheckConstraint(
                    "CK_ServiceTypes_Modes",
                    """
                    ("StorageKind" IN (0, 1, 2) AND "RoutePointMode" BETWEEN 0 AND 3)
                    AND ("IsSystem" OR "StorageKind" = 2)
                    AND ("StorageKind" <> 2 OR "RoutePointMode" IN (0, 2))
                    AND ("RoutePointMode" <> 1 OR "StorageKind" = 1)
                    AND ("RoutePointMode" <> 3 OR "StorageKind" = 0)
                    """);
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Revision).IsRequired().IsConcurrencyToken().HasDefaultValue(1L);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Property(x => x.NameEn).IsRequired(false).HasMaxLength(50);
            builder.Property(x => x.Code).IsRequired(false).HasMaxLength(10);
            builder.Property(x => x.IsDuration).IsRequired();
            builder.Property(x => x.IsSystem).IsRequired();
            builder.Property(x => x.StorageKind).HasConversion<short>().IsRequired();
            builder.Property(x => x.RoutePointMode).HasConversion<short>().IsRequired();
            builder.Ignore(x => x.IsRoute);
            builder.HasIndex(x => x.Code).IsUnique();
        }
    }
}
