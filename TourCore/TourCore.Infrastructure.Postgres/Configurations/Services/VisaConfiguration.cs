using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Configurations;

public sealed class VisaConfiguration : IEntityTypeConfiguration<VisaDocument>, IEntityTypeConfiguration<VisaDeadline>
{
    public void Configure(EntityTypeBuilder<VisaDocument> builder)
    {
        builder.ToTable("VisaDocuments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired(false);
        builder.HasMany(x => x.Countries).WithMany().UsingEntity(
            "VisaDocumentCountries",
            right => right.HasOne(typeof(Country)).WithMany().HasForeignKey("CountryId").OnDelete(DeleteBehavior.Restrict),
            left => left.HasOne(typeof(VisaDocument)).WithMany().HasForeignKey("DocumentId").OnDelete(DeleteBehavior.Cascade),
            join => join.HasKey("DocumentId", "CountryId"));
    }

    public void Configure(EntityTypeBuilder<VisaDeadline> builder)
    {
        builder.ToTable("VisaDeadlines", table =>
            table.HasCheckConstraint("CK_VisaDeadlines_Dates", "\"SubmissionDate\" <= \"ArrivalDate\""));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Revision).IsConcurrencyToken().HasDefaultValue(1L);
        builder.HasOne<ServiceItem>().WithMany().HasForeignKey(x => x.ServiceItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.ServiceItemId, x.CityId, x.ArrivalDate })
            .IsUnique().HasDatabaseName("UX_VisaDeadlines_Entry");
    }
}
