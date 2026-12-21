using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class SavedJobsConfiguration : IEntityTypeConfiguration<SavedJobs>
{
    public void Configure(EntityTypeBuilder<SavedJobs> builder)
    {
        builder.HasKey(saved => saved.Id);

        builder.Property(saved => saved.Notes)
            .HasMaxLength(ModelConstants.SavedJobs.NotesMaxLength);

        builder.Property(saved => saved.SavedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(saved => saved.CandidateProfile)
            .WithMany(profile => profile.savedJobs)
            .HasForeignKey(saved => saved.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(saved => saved.Job)
            .WithMany(job => job.SavedByCandidates)
            .HasForeignKey(saved => saved.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(saved => new { saved.CandidateProfileId, saved.JobId })
            .IsUnique()
            .HasDatabaseName("UX_SavedJobs_CandidateProfileId_JobId");
    }
}
