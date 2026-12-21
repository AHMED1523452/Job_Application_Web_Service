namespace JobApplication.Domain.Entities;

/// <summary>Associates an application user with a chat and stores that participant's chat read position.</summary>
public sealed class ChatParticipant
{
    private ChatParticipant()
    {
    }

    internal ChatParticipant(Chat chat, Guid userId, DateTime joinedAtUtc)
    {
        Chat = chat;
        ChatId = chat.Id;
        UserId = userId;
        JoinedAtUtc = joinedAtUtc;
    }

    public Guid ChatId { get; private set; }
    public Chat Chat { get; private set; } = null!;

    public Guid UserId { get; private set; }

    public DateTime JoinedAtUtc { get; private set; }
    public DateTime? LastReadAtUtc { get; private set; }

    public void MarkAsRead(DateTime readAtUtc)
    {
        LastReadAtUtc = readAtUtc;
    }
}
