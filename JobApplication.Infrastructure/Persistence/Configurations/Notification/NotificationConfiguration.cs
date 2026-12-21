using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class NotificationConfiguration : BaseEntityConfiguration<Notification>
{
    public override void Configure(EntityTypeBuilder<Notification> builder)
    {
        base.Configure(builder);

        builder.HasKey(notification => notification.Id);

        builder.Property(notification => notification.Title)
            .HasMaxLength(ModelConstants.Notifications.TitleMaxLength)
            .IsRequired();

        builder.Property(notification => notification.Message)
            .HasMaxLength(ModelConstants.Notifications.MessageMaxLength)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(notification => notification.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(notification => new { notification.UserId, notification.IsRead })
            .HasDatabaseName("IX_Notifications_UserId_IsRead");

        builder.HasIndex(notification => notification.CreatedAt)
            .HasDatabaseName("IX_Notifications_CreatedAt");
    }
}
