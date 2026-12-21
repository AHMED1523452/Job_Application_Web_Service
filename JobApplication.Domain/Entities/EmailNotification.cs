using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class EmailNotification
    {
        private EmailNotification()
        {
        }

        internal EmailNotification(
            Guid userId,
            long? notificationId,
            string recipientEmail,
            string subject,
            string body,
            EmailStatus status)
        {
            UserId = userId;
            NotificationId = notificationId;
            RecipientEmail = recipientEmail;
            Subject = subject;
            Body = body;
            Status = status;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; private set; }
        public Guid UserId { get; private set; }

        public long? NotificationId { get; private set; }

        public Notification? Notification { get; private set; }

        public string RecipientEmail { get; private set; } = null!;

        public string Subject { get; private set; } = null!;

        public string Body { get; private set; } = null!;

        public EmailStatus Status { get; private set; }

        public DateTime? SentAtUtc { get; private set; }

        public DateTime? FailedAtUtc { get; private set; }

        public string? ErrorMessage { get; private set; }

        public int RetryCount { get; private set; }

        public void MarkAsSent(DateTime sentAtUtc)
        {
            Status = EmailStatus.Sent;
            SentAtUtc = sentAtUtc;
        }

        public void MarkAsFailed(string errorMessage, DateTime failedAtUtc)
        {
            Status = EmailStatus.Failed;
            FailedAtUtc = failedAtUtc;
            ErrorMessage = errorMessage;
        }

        public void PrepareForRetry()
        {
            RetryCount++;
            Status = EmailStatus.Pending;
            FailedAtUtc = null;
            ErrorMessage = null;
        }
    }
}
