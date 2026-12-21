using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class SearchHistoryConfiguration : IEntityTypeConfiguration<SearchHistory>
{
    public void Configure(EntityTypeBuilder<SearchHistory> builder)
    {
        builder.HasKey(history => history.Id);

        builder.Property(history => history.SearchQuery)
            .HasMaxLength(ModelConstants.SearchHistories.SearchQueryMaxLength)
            .IsRequired();

        builder.Property(history => history.FiltersJson)
            .HasMaxLength(ModelConstants.SearchHistories.FiltersJsonMaxLength);

        builder.Property(history => history.SearchedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(history => history.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(history => new { history.UserId, history.SearchedAt })
            .HasDatabaseName("IX_SearchHistories_UserId_SearchedAt");

        builder.HasIndex(history => history.SearchQuery)
            .HasDatabaseName("IX_SearchHistories_SearchQuery");
    }
}
