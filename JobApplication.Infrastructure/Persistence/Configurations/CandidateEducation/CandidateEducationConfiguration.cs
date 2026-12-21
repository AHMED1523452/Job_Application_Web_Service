using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateEducationConfiguration : BaseEntityConfiguration<CandidateEducation>
{
    public override void Configure(EntityTypeBuilder<CandidateEducation> builder)
    {
        base.Configure(builder);

        builder.HasKey(education => education.Id);

        builder.Property(education => education.InstitutionName)
            .HasMaxLength(ModelConstants.CandidateEducations.InstitutionNameMaxLength)
            .IsRequired();

        builder.Property(education => education.Degree)
            .HasMaxLength(ModelConstants.CandidateEducations.DegreeMaxLength)
            .IsRequired();

        builder.Property(education => education.FieldOfStudy)
            .HasMaxLength(ModelConstants.CandidateEducations.FieldOfStudyMaxLength);

        builder.Property(education => education.GradeOrGpa)
            .HasMaxLength(ModelConstants.CandidateEducations.GradeOrGpaMaxLength);

        builder.Property(education => education.Description)
            .HasMaxLength(ModelConstants.CandidateEducations.DescriptionMaxLength);

        builder.HasOne(education => education.CandidateProfile)
            .WithMany(profile => profile.educations)
            .HasForeignKey(education => education.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(education => education.CandidateProfileId)
            .HasDatabaseName("IX_CandidateEducations_CandidateProfileId");
    }
}
