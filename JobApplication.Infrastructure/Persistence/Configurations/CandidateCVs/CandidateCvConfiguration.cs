using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateCvConfiguration : IEntityTypeConfiguration<CandidateCVs>
{
    public void Configure(EntityTypeBuilder<CandidateCVs> builder)
    {
        builder.HasKey(cv => cv.Id);

        builder.Property(cv => cv.OriginalFileName)
            .HasMaxLength(ModelConstants.CandidateCvs.OriginalFileNameMaxLength)
            .IsRequired();

        builder.Property(cv => cv.StoragePath)
            .HasMaxLength(ModelConstants.CandidateCvs.StoragePathMaxLength)
            .IsRequired();

        builder.Property(cv => cv.ContentType)
            .HasMaxLength(ModelConstants.CandidateCvs.ContentTypeMaxLength)
            .IsRequired();

        builder.Property(cv => cv.FileHash)
            .HasMaxLength(ModelConstants.CandidateCvs.FileHashMaxLength);

        builder.Property(cv => cv.UploadedAtUtc).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(cv => cv.CandidateProfile)
            .WithMany(profile => profile.CVs)
            .HasForeignKey(cv => cv.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cv => cv.Extraction)
            .WithOne(extraction => extraction.CandidateCv)
            .HasForeignKey<CandidateCvExtraction>(extraction => extraction.CandidateCvId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(cv => cv.CandidateProfileId)
            .HasDatabaseName("IX_CandidateCVs_CandidateProfileId");

        builder.HasIndex(cv => cv.FileHash)
            .HasDatabaseName("IX_CandidateCVs_FileHash");

        builder.HasIndex(cv => cv.ProcessingStatus)
            .HasDatabaseName("IX_CandidateCVs_ProcessingStatus");
    }
}
