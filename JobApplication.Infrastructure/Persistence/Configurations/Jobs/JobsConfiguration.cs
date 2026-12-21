using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class JobsConfiguration : BaseEntityConfiguration<Jobs>
{
    public override void Configure(EntityTypeBuilder<Jobs> builder)
    {
        base.Configure(builder);

        builder.HasKey(job => job.Id);

        builder.Property(job => job.Title)
            .HasMaxLength(ModelConstants.Jobs.TitleMaxLength)
            .IsRequired();

        builder.Property(job => job.Description)
            .HasMaxLength(ModelConstants.Jobs.DescriptionMaxLength);

        builder.Property(job => job.Address)
            .HasMaxLength(ModelConstants.Jobs.AddressMaxLength);

        builder.Property(job => job.Location)
            .HasMaxLength(ModelConstants.Jobs.LocationMaxLength)
            .IsRequired();

        builder.Property(job => job.LocationPoint).HasColumnType("geography");

        builder.Property(job => job.Longitude).HasPrecision(9, 6);
        builder.Property(job => job.Latitude).HasPrecision(9, 6);

        builder.HasOne(job => job.JobCategory)
            .WithMany(category => category.Jobs)
            .HasForeignKey(job => job.JobCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(job => job.HrProfile)
            .WithMany(profile => profile.Jobs)
            .HasForeignKey(job => job.HrProfileId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(job => job.jobApplications)
            .WithOne(application => application.Job)
            .HasForeignKey(application => application.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(job => job.HrProfileId)
            .HasDatabaseName("IX_Jobs_HrProfileId");

        builder.HasIndex(job => job.JobCategoryId)
            .HasDatabaseName("IX_Jobs_JobCategoryId");

        builder.HasIndex(job => job.jobStatus)
            .HasDatabaseName("IX_Jobs_JobStatus");

        builder.HasIndex(job => job.ApplicationDeadlineUtc)
            .HasDatabaseName("IX_Jobs_ApplicationDeadlineUtc");

        builder.HasIndex(job => job.Title)
            .HasDatabaseName("IX_Jobs_Title");

        builder.HasIndex(job => new { job.jobStatus, job.JobCategoryId, job.IsDeleted })
            .HasDatabaseName("IX_Jobs_Search");
    }
}
