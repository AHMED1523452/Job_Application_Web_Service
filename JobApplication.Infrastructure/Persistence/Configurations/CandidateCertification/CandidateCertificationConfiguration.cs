using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateCertificationConfiguration : BaseEntityConfiguration<CandidateCertification>
{
    public override void Configure(EntityTypeBuilder<CandidateCertification> builder)
    {
        base.Configure(builder);

        builder.HasKey(certification => certification.Id);

        builder.Property(certification => certification.Name)
            .HasMaxLength(ModelConstants.CandidateCertifications.NameMaxLength)
            .IsRequired();

        builder.Property(certification => certification.IssuingOrganization)
            .HasMaxLength(ModelConstants.CandidateCertifications.IssuingOrganizationMaxLength)
            .IsRequired();

        builder.Property(certification => certification.CredentialId)
            .HasMaxLength(ModelConstants.CandidateCertifications.CredentialIdMaxLength);

        builder.Property(certification => certification.CredentialUrl)
            .HasMaxLength(ModelConstants.CandidateCertifications.CredentialUrlMaxLength);

        builder.HasOne(certification => certification.CandidateProfile)
            .WithMany(profile => profile.certifications)
            .HasForeignKey(certification => certification.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(certification => certification.CandidateProfileId)
            .HasDatabaseName("IX_CandidateCertifications_CandidateProfileId");
    }
}
