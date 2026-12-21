using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class MatchingHistory
    {
        private MatchingHistory()
        {
        }

        internal MatchingHistory(
            Guid candidateProfileId,
            Guid jobId,
            double matchScore,
            string algorithmVersion,
            string status,
            DateTime matchedAt)
        {
            CandidateProfileId = candidateProfileId;
            JobId = jobId;
            MatchScore = matchScore;
            AlgorithmVersion = algorithmVersion;
            Status = status;
            MatchedAt = matchedAt;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> CandidateProfile (OnDelete: Cascade)
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        // FK -> Job (OnDelete: Cascade)
        public Guid JobId { get; private set; }
        public Jobs Job { get; private set; } = null!;

        public double MatchScore { get; private set; }
        public string AlgorithmVersion { get; private set; } = null!;
        public string Status { get; private set; } = null!;
        public DateTime MatchedAt { get; private set; }
    }
}
