using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class JobRecommendation
    {
        private JobRecommendation()
        {
        }

        internal JobRecommendation(
            Guid jobId,
            Guid candidateProfileId,
            decimal matchScore,
            string? reason,
            DateTime createdAtUtc)
        {
            JobId = jobId;
            CandidateProfileId = candidateProfileId;
            MatchScore = matchScore;
            Reason = reason;
            CreatedAtUtc = createdAtUtc;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }
        public Guid JobId { get; private set; }

        public Jobs Job { get; private set; } = null!;

        public Guid CandidateProfileId { get; private set; }

        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public decimal MatchScore { get; private set; }

        public string? Reason { get; private set; }

        public bool IsViewed { get; private set; }

        public bool IsDismissed { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public void MarkAsViewed()
        {
            IsViewed = true;
        }

        public void Dismiss()
        {
            IsDismissed = true;
        }
    }
}
