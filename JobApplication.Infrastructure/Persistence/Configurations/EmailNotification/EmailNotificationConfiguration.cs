using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class EmailNotificationConfiguration : IEntityTypeConfiguration<EmailNotification>
{
    public void Configure(EntityTypeBuilder<EmailNotification> builder)
    {
        builder.HasKey(email => email.Id);

        builder.Property(email => email.RecipientEmail)
            .HasMaxLength(ModelConstants.EmailNotifications.RecipientEmailMaxLength)
            .IsRequired();

        builder.Property(email => email.Subject)
            .HasMaxLength(ModelConstants.EmailNotifications.SubjectMaxLength)
            .IsRequired();

        builder.Property(email => email.Body)
            .HasMaxLength(ModelConstants.EmailNotifications.BodyMaxLength)
            .IsRequired();

        builder.Property(email => email.ErrorMessage)
            .HasMaxLength(ModelConstants.EmailNotifications.ErrorMessageMaxLength);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(email => email.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(email => email.Notification)
            .WithMany()
            .HasForeignKey(email => email.NotificationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(email => email.Status)
            .HasDatabaseName("IX_EmailNotifications_Status");

        builder.HasIndex(email => email.UserId)
            .HasDatabaseName("IX_EmailNotifications_UserId");

        builder.HasIndex(email => email.NotificationId)
            .HasDatabaseName("IX_EmailNotifications_NotificationId");
    }
}
