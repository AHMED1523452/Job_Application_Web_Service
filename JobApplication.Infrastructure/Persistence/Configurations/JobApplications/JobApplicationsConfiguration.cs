using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class JobApplicationsConfiguration : BaseEntityConfiguration<JobApplications>
{
    public override void Configure(EntityTypeBuilder<JobApplications> builder)
    {
        base.Configure(builder);

        builder.HasKey(application => application.Id);

        builder.Property(application => application.RejectionReason)
            .HasMaxLength(ModelConstants.JobApplications.RejectionReasonMaxLength);

        builder.Property(application => application.CoverLetter)
            .HasMaxLength(ModelConstants.JobApplications.CoverLetterMaxLength);

        builder.HasOne(application => application.CandidateProfile)
            .WithMany(profile => profile.Applications)
            .HasForeignKey(application => application.CandidateProfileId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(application => application.CandidateCv)
            .WithMany(cv => cv.Applications)
            .HasForeignKey(application => application.CandidateCvId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(application => application.AtsAnalysis)
            .WithOne(analysis => analysis.JobApplication)
            .HasForeignKey<AtsAnalysis>(analysis => analysis.JobApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(application => application.JobId)
            .HasDatabaseName("IX_JobApplications_JobId");

        builder.HasIndex(application => application.CandidateProfileId)
            .HasDatabaseName("IX_JobApplications_CandidateProfileId");

        builder.HasIndex(application => application.CandidateCvId)
            .HasDatabaseName("IX_JobApplications_CandidateCvId");

        builder.HasIndex(application => application.Status)
            .HasDatabaseName("IX_JobApplications_Status");

        builder.HasIndex(application => application.AppliedAtUtc)
            .HasDatabaseName("IX_JobApplications_AppliedAtUtc");

        builder.HasIndex(application => new { application.JobId, application.CandidateProfileId })
            .IsUnique()
            .HasDatabaseName("UX_JobApplications_JobId_CandidateProfileId");
    }
}
