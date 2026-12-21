using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateView
    {
        private CandidateView()
        {
        }

        internal CandidateView(Guid candidateProfileId, Guid? hrProfileId, DateTime viewedAt)
        {
            CandidateProfileId = candidateProfileId;
            HrProfileId = hrProfileId;
            ViewedAt = viewedAt;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> CandidateProfile (OnDelete: Cascade)
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        // FK -> HrProfile (OnDelete: SetNull, nullable)
        public Guid? HrProfileId { get; private set; }
        public HrProfile? HrProfile { get; private set; }

        public DateTime ViewedAt { get; private set; }
    }
}
