using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateRecommendationConfiguration : BaseEntityConfiguration<CandidateRecommendation>
{
    public override void Configure(EntityTypeBuilder<CandidateRecommendation> builder)
    {
        base.Configure(builder);

        builder.HasKey(recommendation => recommendation.Id);

        builder.Property(recommendation => recommendation.MatchScore)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(recommendation => recommendation.Reason)
            .HasMaxLength(ModelConstants.CandidateRecommendations.ReasonMaxLength);

        builder.HasOne(recommendation => recommendation.Job)
            .WithMany(job => job.CandidateRecommendations)
            .HasForeignKey(recommendation => recommendation.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(recommendation => recommendation.CandidateProfile)
            .WithMany(profile => profile.CandidateRecommendations)
            .HasForeignKey(recommendation => recommendation.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(recommendation => new { recommendation.CandidateProfileId, recommendation.JobId })
            .IsUnique()
            .HasDatabaseName("UX_CandidateRecommendations_CandidateProfileId_JobId");
    }
}
