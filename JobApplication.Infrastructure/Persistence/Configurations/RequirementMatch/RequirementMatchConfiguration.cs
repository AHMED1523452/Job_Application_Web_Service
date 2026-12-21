using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class RequirementMatchConfiguration : BaseEntityConfiguration<RequirementMatch>
{
    public override void Configure(EntityTypeBuilder<RequirementMatch> builder)
    {
        base.Configure(builder);

        builder.HasKey(match => match.Id);

        builder.Property(match => match.Score)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(match => match.Evidence)
            .HasMaxLength(ModelConstants.RequirementMatches.EvidenceMaxLength);

        builder.Property(match => match.Reason)
            .HasMaxLength(ModelConstants.RequirementMatches.ReasonMaxLength);

        builder.HasOne(match => match.JobRequirement)
            .WithMany(requirement => requirement.RequirementMatches)
            .HasForeignKey(match => match.JobRequirementId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(match => match.AtsAnalysisId)
            .HasDatabaseName("IX_RequirementMatches_AtsAnalysisId");

        builder.HasIndex(match => match.JobRequirementId)
            .HasDatabaseName("IX_RequirementMatches_JobRequirementId");
    }
}
