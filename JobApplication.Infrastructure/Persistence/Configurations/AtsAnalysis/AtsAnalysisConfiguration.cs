using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class AtsAnalysisConfiguration : BaseEntityConfiguration<AtsAnalysis>
{
    public override void Configure(EntityTypeBuilder<AtsAnalysis> builder)
    {
        base.Configure(builder);

        builder.HasKey(analysis => analysis.Id);

        builder.Property(analysis => analysis.AtsScore)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(analysis => analysis.RequirementsScore)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(analysis => analysis.FinalScore)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(analysis => analysis.AnalyzedAtUtc).HasDefaultValueSql("GETUTCDATE()");

        builder.HasMany(analysis => analysis.RequirementMatches)
            .WithOne(match => match.AtsAnalysis)
            .HasForeignKey(match => match.AtsAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(analysis => analysis.JobApplicationId)
            .IsUnique()
            .HasDatabaseName("UX_AtsAnalyses_JobApplicationId");

        builder.HasIndex(analysis => analysis.Decision)
            .HasDatabaseName("IX_AtsAnalyses_Decision");
    }
}
