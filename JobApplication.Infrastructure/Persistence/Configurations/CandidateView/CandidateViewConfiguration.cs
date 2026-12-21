using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateViewConfiguration : IEntityTypeConfiguration<CandidateView>
{
    public void Configure(EntityTypeBuilder<CandidateView> builder)
    {
        builder.HasKey(view => view.Id);

        builder.Property(view => view.ViewedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(view => view.CandidateProfile)
            .WithMany()
            .HasForeignKey(view => view.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(view => view.HrProfile)
            .WithMany()
            .HasForeignKey(view => view.HrProfileId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(view => new { view.CandidateProfileId, view.ViewedAt })
            .HasDatabaseName("IX_CandidateViews_CandidateProfileId_ViewedAt");

        builder.HasIndex(view => view.HrProfileId)
            .HasDatabaseName("IX_CandidateViews_HrProfileId");
    }
}
