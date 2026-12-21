using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateSkillConfiguration : BaseEntityConfiguration<CandidateSkill>
{
    public override void Configure(EntityTypeBuilder<CandidateSkill> builder)
    {
        base.Configure(builder);

        builder.HasKey(skill => skill.Id);

        builder.Property(skill => skill.Id)
            .HasMaxLength(ModelConstants.CandidateSkills.IdMaxLength);

        builder.HasOne(skill => skill.CandidateProfile)
            .WithMany(profile => profile.Skills)
            .HasForeignKey(skill => skill.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(skill => skill.Skill)
            .WithMany(skill => skill.CandidateSkills)
            .HasForeignKey(skill => skill.SkillId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(skill => skill.CandidateProfileId)
            .HasDatabaseName("IX_CandidateSkills_CandidateProfileId");

        builder.HasIndex(skill => new { skill.CandidateProfileId, skill.SkillId })
            .IsUnique()
            .HasDatabaseName("UX_CandidateSkills_CandidateProfileId_SkillId");
    }
}
