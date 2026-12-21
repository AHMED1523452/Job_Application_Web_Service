using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateExperienceConfiguration : BaseEntityConfiguration<CandidateExperience>
{
    public override void Configure(EntityTypeBuilder<CandidateExperience> builder)
    {
        base.Configure(builder);

        builder.HasKey(experience => experience.Id);

        builder.Property(experience => experience.JobTitle)
            .HasMaxLength(ModelConstants.CandidateExperiences.JobTitleMaxLength)
            .IsRequired();

        builder.Property(experience => experience.CompanyName)
            .HasMaxLength(ModelConstants.CandidateExperiences.CompanyNameMaxLength)
            .IsRequired();

        builder.Property(experience => experience.Location)
            .HasMaxLength(ModelConstants.CandidateExperiences.LocationMaxLength);

        builder.Property(experience => experience.Description)
            .HasMaxLength(ModelConstants.CandidateExperiences.DescriptionMaxLength);

        builder.HasOne(experience => experience.CandidateProfile)
            .WithMany(profile => profile.experiences)
            .HasForeignKey(experience => experience.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(experience => experience.CandidateProfileId)
            .HasDatabaseName("IX_CandidateExperiences_CandidateProfileId");
    }
}
