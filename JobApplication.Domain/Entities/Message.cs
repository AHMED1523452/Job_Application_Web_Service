namespace JobApplication.Domain.Entities
{
    public class Message
    {
        private Message()
        {
        }

        internal Message(Guid chatId, Guid? senderId, string content, Guid? mediaFileId, DateTime sentAt)
        {
            ChatId = chatId;
            SenderId = senderId;
            Content = content;
            MediaFileId = mediaFileId;
            SentAt = sentAt;
            EditedAt = sentAt;
        }

        public Guid Id { get; private set; }

        // FK -> Chat (OnDelete: Cascade)
        public Guid ChatId { get; private set; }
        public Chat Chat { get; private set; } = null!;

        // FK -> ApplicationUser (sender) (OnDelete: SetNull, nullable)
        public Guid? SenderId { get; private set; }

        public string Content { get; private set; } = null!;

        // FK -> MediaFile (attachment) (OnDelete: SetNull, nullable)
        public Guid? MediaFileId { get; private set; }
        public MediaFile? MediaFile { get; private set; }

        public bool IsRead { get; private set; }
        public DateTime SentAt { get; private set; }
        public DateTime EditedAt { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public bool IsDeleted { get; private set; }

        public void MarkAsRead()
        {
            IsRead = true;
        }

        public void Edit(string content)
        {
            Content = content;
            EditedAt = DateTime.UtcNow;
        }

        public void Delete()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            Content = string.Empty;
        }
    }
}
