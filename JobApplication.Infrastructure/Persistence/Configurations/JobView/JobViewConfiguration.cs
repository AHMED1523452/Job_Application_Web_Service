using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class JobViewConfiguration : IEntityTypeConfiguration<JobView>
{
    public void Configure(EntityTypeBuilder<JobView> builder)
    {
        builder.HasKey(view => view.Id);

        builder.Property(view => view.IpAddress)
            .HasMaxLength(ModelConstants.Common.IpAddressMaxLength);

        builder.Property(view => view.UserAgent)
            .HasMaxLength(ModelConstants.JobViews.UserAgentMaxLength);

        builder.Property(view => view.ViewedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(view => view.Job)
            .WithMany(job => job.Views)
            .HasForeignKey(view => view.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(view => view.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(view => new { view.JobId, view.ViewedAt })
            .HasDatabaseName("IX_JobViews_JobId_ViewedAt");

        builder.HasIndex(view => view.UserId)
            .HasDatabaseName("IX_JobViews_UserId");
    }
}
