using JobApplication.Domain.Enums;

namespace JobApplication.Domain.Entities
{
    public class Notification : baseClass
    {
        private Notification()
        {
        }

        internal Notification(Guid userId, NotificationType type, string title, string message, string actor)
            : base(actor)
        {
            UserId = userId;
            Type = type;
            Title = title;
            Message = message;
        }

        public long Id { get; private set; }
        public Guid UserId { get; private set; }

        public NotificationType Type { get; private set; }

        public string Title { get; private set; } = null!;

        public string Message { get; private set; } = null!;

        public bool IsRead { get; private set; }

        public DateTime? ReadAtUtc { get; private set; }

        public void MarkAsRead()
        {
            IsRead = true;
            ReadAtUtc = DateTime.UtcNow;
        }
    }
}
