using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class ChatConfiguration : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        builder.HasKey(chat => chat.Id);

        builder.Property(chat => chat.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(chat => chat.CandidateProfile)
            .WithMany()
            .HasForeignKey(chat => chat.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(chat => chat.HrProfile)
            .WithMany()
            .HasForeignKey(chat => chat.HrProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(chat => chat.JobApplication)
            .WithMany(application => application.Chats)
            .HasForeignKey(chat => chat.JobApplicationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(chat => new { chat.CandidateProfileId, chat.HrProfileId })
            .IsUnique()
            .HasDatabaseName("UX_Chats_CandidateProfileId_HrProfileId");

        builder.HasIndex(chat => chat.JobApplicationId)
            .HasDatabaseName("IX_Chats_JobApplicationId");

        builder.HasIndex(chat => chat.LastMessageAt)
            .HasDatabaseName("IX_Chats_LastMessageAt");
    }
}
