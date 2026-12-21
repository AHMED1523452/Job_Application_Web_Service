using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateCvExtractionConfiguration : IEntityTypeConfiguration<CandidateCvExtraction>
{
    public void Configure(EntityTypeBuilder<CandidateCvExtraction> builder)
    {
        builder.HasKey(extraction => extraction.Id);

        builder.Property(extraction => extraction.ErrorMessage)
            .HasMaxLength(ModelConstants.CandidateCvExtractions.ErrorMessageMaxLength);

        builder.Property(extraction => extraction.CreatedAtUtc).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(extraction => extraction.CandidateCvId)
            .IsUnique()
            .HasDatabaseName("UX_CandidateCvExtractions_CandidateCvId");

        builder.HasIndex(extraction => extraction.Status)
            .HasDatabaseName("IX_CandidateCvExtractions_Status");
    }
}
