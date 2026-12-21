using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidatePreferenceConfiguration : BaseEntityConfiguration<CandidatePreference>
{
    public override void Configure(EntityTypeBuilder<CandidatePreference> builder)
    {
        base.Configure(builder);

        builder.HasKey(preference => preference.Id);

        builder.Property(preference => preference.MinimumMatchScore)
            .HasPrecision(ModelConstants.Common.ScorePrecision, ModelConstants.Common.ScoreScale);

        builder.Property(preference => preference.PreferredLocation)
            .HasMaxLength(ModelConstants.CandidatePreferences.PreferredLocationMaxLength);

        builder.HasIndex(preference => preference.CandidateProfileId)
            .IsUnique()
            .HasDatabaseName("UX_CandidatePreferences_CandidateProfileId");
    }
}
