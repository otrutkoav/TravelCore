using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class ServiceParameterConfiguration : IEntityTypeConfiguration<ServiceParameter>
{
    public void Configure(EntityTypeBuilder<ServiceParameter> builder)
    {
        builder.ToTable("ServiceParameters");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(ServiceItem.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(ServiceItem.NameLength).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(ServiceItem.CodeLength).IsRequired();
        builder.HasIndex(x => new { x.ServiceTypeId, x.Code }).IsUnique();
        builder.HasOne<ServiceType>().WithMany(x => x.Parameters)
            .HasForeignKey(x => x.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Values).WithOne()
            .HasForeignKey(x => x.ParameterId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ServiceParameterValueConfiguration : IEntityTypeConfiguration<ServiceParameterValue>
{
    public void Configure(EntityTypeBuilder<ServiceParameterValue> builder)
    {
        builder.ToTable("ServiceParameterValues");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(ServiceItem.NameLength).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(ServiceItem.NameLength).IsRequired(false);
        builder.Property(x => x.Code).HasMaxLength(ServiceItem.CodeLength).IsRequired();
        builder.HasIndex(x => new { x.ParameterId, x.Code }).IsUnique();
        builder.HasAlternateKey(x => new { x.ParameterId, x.Id });
    }
}

public sealed class ServiceVariantValueConfiguration : IEntityTypeConfiguration<ServiceVariantValue>
{
    public void Configure(EntityTypeBuilder<ServiceVariantValue> builder)
    {
        builder.ToTable("ServiceVariantValues");
        builder.HasKey(x => new { x.VariantId, x.ParameterId });
        builder.HasOne<ServiceParameterValue>().WithMany()
            .HasForeignKey(x => new { x.ParameterId, x.ValueId })
            .HasPrincipalKey(x => new { x.ParameterId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
