using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasKey(message => message.Id);

        builder.Property(message => message.Content)
            .HasMaxLength(ModelConstants.Messages.ContentMaxLength)
            .IsRequired();

        builder.Property(message => message.SentAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(message => message.Chat)
            .WithMany(chat => chat.Messages)
            .HasForeignKey(message => message.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(message => message.SenderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(message => message.MediaFile)
            .WithMany()
            .HasForeignKey(message => message.MediaFileId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(message => new { message.ChatId, message.SentAt })
            .HasDatabaseName("IX_Messages_ChatId_SentAt");

        builder.HasIndex(message => message.SenderId)
            .HasDatabaseName("IX_Messages_SenderId");

        builder.HasIndex(message => new { message.ChatId, message.IsRead })
            .HasDatabaseName("IX_Messages_ChatId_IsRead");
    }
}
