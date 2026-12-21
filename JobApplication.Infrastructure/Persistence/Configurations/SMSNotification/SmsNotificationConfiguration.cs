using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class SmsNotificationConfiguration : BaseEntityConfiguration<SMSNotification>
{
    public override void Configure(EntityTypeBuilder<SMSNotification> builder)
    {
        base.Configure(builder);

        builder.HasKey(sms => sms.Id);

        builder.Property(sms => sms.PhoneNumber)
            .HasMaxLength(ModelConstants.SmsNotifications.PhoneNumberMaxLength)
            .IsRequired();

        builder.Property(sms => sms.Message)
            .HasMaxLength(ModelConstants.SmsNotifications.MessageMaxLength)
            .IsRequired();

        builder.Property(sms => sms.Provider)
            .HasMaxLength(ModelConstants.SmsNotifications.ProviderMaxLength);

        builder.Property(sms => sms.ProviderMessageId)
            .HasMaxLength(ModelConstants.SmsNotifications.ProviderMessageIdMaxLength);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(sms => sms.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(sms => sms.Status)
            .HasDatabaseName("IX_SMSNotifications_Status");

        builder.HasIndex(sms => sms.UserId)
            .HasDatabaseName("IX_SMSNotifications_UserId");
    }
}
