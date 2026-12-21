using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class Chat
    {
        private Chat()
        {
        }

        internal Chat(Guid candidateProfileId, Guid hrProfileId, Guid? jobApplicationId, DateTime createdAt)
        {
            CandidateProfileId = candidateProfileId;
            HrProfileId = hrProfileId;
            JobApplicationId = jobApplicationId;
            CreatedAt = createdAt;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // The chat is between one candidate and one recruiter.
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public Guid HrProfileId { get; private set; }
        public HrProfile HrProfile { get; private set; } = null!;

        // Optional context for conversations that are tied to a specific application.
        public Guid? JobApplicationId { get; private set; }
        public JobApplications? JobApplication { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? LastMessageAt { get; private set; }

        public ICollection<ChatParticipant> Participants { get; private set; } = new List<ChatParticipant>();
        public ICollection<Message> Messages { get; private set; } = new List<Message>();

        public void RegisterMessage(DateTime sentAt)
        {
            LastMessageAt = sentAt;
        }

        public void AddParticipant(ChatParticipant participant)
        {
            Participants.Add(participant);
        }
    }
}
