using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateExperience : baseClass
    {
        private CandidateExperience()
        {
        }

        internal CandidateExperience(
            Guid candidateProfileId,
            string jobTitle,
            string companyName,
            string? location,
            DateOnly startDate,
            DateOnly? endDate,
            bool isCurrent,
            string? description,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = Guid.NewGuid();
            CandidateProfileId = candidateProfileId;
            JobTitle = jobTitle;
            CompanyName = companyName;
            Location = location;
            StartDate = startDate;
            EndDate = endDate;
            IsCurrent = isCurrent;
            Description = description;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> CandidateProfile (OnDelete: Cascade)
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public string JobTitle { get; private set; } = null!;
        public string CompanyName { get; private set; } = null!;
        public string? Location { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly? EndDate { get; private set; }
        public bool IsCurrent { get; private set; }
        public string? Description { get; private set; }

        public void Update(
            string jobTitle,
            string companyName,
            string? location,
            DateOnly startDate,
            DateOnly? endDate,
            bool isCurrent,
            string? description,
            string actor,
            string? ipAddress = null)
        {
            JobTitle = jobTitle;
            CompanyName = companyName;
            Location = location;
            StartDate = startDate;
            EndDate = endDate;
            IsCurrent = isCurrent;
            Description = description;
            MarkUpdated(actor, ipAddress);
        }
    }
}
