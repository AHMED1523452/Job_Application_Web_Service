using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class JobRecommendationConfiguration : IEntityTypeConfiguration<JobRecommendation>
{
    public void Configure(EntityTypeBuilder<JobRecommendation> builder)
    {
        builder.HasKey(recommendation => recommendation.Id);

        builder.Property(recommendation => recommendation.MatchScore)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(recommendation => recommendation.Reason)
            .HasMaxLength(ModelConstants.JobRecommendations.ReasonMaxLength);

        builder.Property(recommendation => recommendation.CreatedAtUtc).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(recommendation => recommendation.Job)
            .WithMany(job => job.JobRecommendations)
            .HasForeignKey(recommendation => recommendation.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(recommendation => recommendation.CandidateProfile)
            .WithMany(profile => profile.JobRecommendations)
            .HasForeignKey(recommendation => recommendation.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(recommendation => new { recommendation.CandidateProfileId, recommendation.JobId })
            .IsUnique()
            .HasDatabaseName("UX_JobRecommendations_CandidateProfileId_JobId");
    }
}
