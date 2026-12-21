using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class ChatParticipantConfiguration : IEntityTypeConfiguration<ChatParticipant>
{
    public void Configure(EntityTypeBuilder<ChatParticipant> builder)
    {
        builder.HasKey(participant => new { participant.ChatId, participant.UserId });

        builder.Property(participant => participant.JoinedAtUtc).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(participant => participant.Chat)
            .WithMany(chat => chat.Participants)
            .HasForeignKey(participant => participant.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(participant => participant.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(participant => participant.UserId)
            .HasDatabaseName("IX_ChatParticipants_UserId");
    }
}
