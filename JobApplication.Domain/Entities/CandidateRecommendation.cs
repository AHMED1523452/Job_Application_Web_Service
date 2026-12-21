using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateRecommendation : baseClass
    {
        private CandidateRecommendation()
        {
        }

        internal CandidateRecommendation(
            Guid jobId,
            Guid candidateProfileId,
            decimal matchScore,
            string? reason,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            JobId = jobId;
            CandidateProfileId = candidateProfileId;
            MatchScore = matchScore;
            Reason = reason;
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

        public void MarkViewed(string actor, string? ipAddress = null)
        {
            IsViewed = true;
            MarkUpdated(actor, ipAddress);
        }

        public void Dismiss(string actor, string? ipAddress = null)
        {
            IsDismissed = true;
            MarkUpdated(actor, ipAddress);
        }
    }
}
