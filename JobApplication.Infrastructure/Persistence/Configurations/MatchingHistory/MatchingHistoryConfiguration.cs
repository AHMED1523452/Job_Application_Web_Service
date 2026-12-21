using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class MatchingHistoryConfiguration : IEntityTypeConfiguration<MatchingHistory>
{
    public void Configure(EntityTypeBuilder<MatchingHistory> builder)
    {
        builder.HasKey(history => history.Id);

        builder.Property(history => history.AlgorithmVersion)
            .HasMaxLength(ModelConstants.MatchingHistories.AlgorithmVersionMaxLength)
            .IsRequired();

        builder.Property(history => history.Status)
            .HasMaxLength(ModelConstants.MatchingHistories.StatusMaxLength)
            .IsRequired();

        builder.Property(history => history.MatchedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(history => history.CandidateProfile)
            .WithMany()
            .HasForeignKey(history => history.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(history => history.Job)
            .WithMany(job => job.MatchingHistories)
            .HasForeignKey(history => history.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(history => new { history.CandidateProfileId, history.MatchedAt })
            .HasDatabaseName("IX_MatchingHistories_CandidateProfileId_MatchedAt");

        builder.HasIndex(history => new { history.JobId, history.MatchedAt })
            .HasDatabaseName("IX_MatchingHistories_JobId_MatchedAt");
    }
}
