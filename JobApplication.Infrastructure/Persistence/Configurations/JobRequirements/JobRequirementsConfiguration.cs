using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class JobRequirementsConfiguration : BaseEntityConfiguration<JobRequirements>
{
    public override void Configure(EntityTypeBuilder<JobRequirements> builder)
    {
        base.Configure(builder);

        builder.HasKey(requirement => requirement.Id);

        builder.Property(requirement => requirement.Name)
            .HasMaxLength(ModelConstants.JobRequirements.NameMaxLength)
            .IsRequired();

        builder.Property(requirement => requirement.Description)
            .HasMaxLength(ModelConstants.JobRequirements.DescriptionMaxLength);

        builder.Property(requirement => requirement.ExpectedValue)
            .HasMaxLength(ModelConstants.JobRequirements.ExpectedValueMaxLength);

        builder.Property(requirement => requirement.Weight)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.HasOne(requirement => requirement.Job)
            .WithMany(job => job.JobRequirements)
            .HasForeignKey(requirement => requirement.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(requirement => requirement.Skill)
            .WithMany()
            .HasForeignKey(requirement => requirement.SkillId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(requirement => requirement.JobId)
            .HasDatabaseName("IX_JobRequirements_JobId");

        builder.HasIndex(requirement => requirement.SkillId)
            .HasDatabaseName("IX_JobRequirements_SkillId");
    }
}
