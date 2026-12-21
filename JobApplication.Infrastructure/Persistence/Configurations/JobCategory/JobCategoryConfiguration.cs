using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class JobCategoryConfiguration : BaseEntityConfiguration<JobCategory>
{
    public override void Configure(EntityTypeBuilder<JobCategory> builder)
    {
        base.Configure(builder);

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .HasMaxLength(ModelConstants.JobCategories.NameMaxLength)
            .IsRequired();

        builder.Property(category => category.Description)
            .HasMaxLength(ModelConstants.JobCategories.DescriptionMaxLength)
            .IsRequired();

        builder.HasIndex(category => category.Name)
            .IsUnique()
            .HasDatabaseName("UX_JobCategories_Name");
    }
}
