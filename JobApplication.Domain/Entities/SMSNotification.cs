using JobApplication.Domain.Enums;

namespace JobApplication.Domain.Entities
{
    public class SMSNotification : baseClass
    {
        private SMSNotification()
        {
        }

        internal SMSNotification(
            Guid? userId,
            string phoneNumber,
            string message,
            SMSNotificationStatus status,
            string? provider,
            string? providerMessageId,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            UserId = userId;
            PhoneNumber = phoneNumber;
            Message = message;
            Status = status;
            Provider = provider;
            ProviderMessageId = providerMessageId;
        }

        [System.ComponentModel.DataAnnotations.Schema.DatabaseGenerated(
            System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> ApplicationUser (OnDelete: SetNull -> make nullable)
        public Guid? UserId { get; private set; }

        public string PhoneNumber { get; private set; } = null!;
        public string Message { get; private set; } = null!;
        public SMSNotificationStatus Status { get; private set; }
        public string? Provider { get; private set; }
        public string? ProviderMessageId { get; private set; }
        public DateTime? SentAt { get; private set; }

        public void MarkAsSent(string providerMessageId, DateTime sentAt, string actor, string? ipAddress = null)
        {
            ProviderMessageId = providerMessageId;
            SentAt = sentAt;
            Status = SMSNotificationStatus.Sent;
            MarkUpdated(actor, ipAddress);
        }

        public void MarkAsFailed(string? providerMessageId, string actor, string? ipAddress = null)
        {
            ProviderMessageId = providerMessageId;
            Status = SMSNotificationStatus.Failed;
            MarkUpdated(actor, ipAddress);
        }
    }
}
