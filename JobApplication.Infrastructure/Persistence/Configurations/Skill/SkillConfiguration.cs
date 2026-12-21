using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class SkillConfiguration : BaseEntityConfiguration<Skill>
{
    public override void Configure(EntityTypeBuilder<Skill> builder)
    {
        base.Configure(builder);

        builder.HasKey(skill => skill.Id);

        builder.Property(skill => skill.Name)
            .HasMaxLength(ModelConstants.Skills.NameMaxLength)
            .IsRequired();

        builder.Property(skill => skill.NormalizedName)
            .HasMaxLength(ModelConstants.Skills.NormalizedNameMaxLength)
            .IsRequired();

        builder.Property(skill => skill.Description)
            .HasMaxLength(ModelConstants.Skills.DescriptionMaxLength);

        builder.HasOne(skill => skill.SkillCategory)
            .WithMany(category => category.Skills)
            .HasForeignKey(skill => skill.SkillCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(skill => skill.NormalizedName)
            .IsUnique()
            .HasDatabaseName("UX_Skills_NormalizedName");

        builder.HasIndex(skill => skill.SkillCategoryId)
            .HasDatabaseName("IX_Skills_SkillCategoryId");
    }
}
