using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateEducation : baseClass
    {
        private CandidateEducation()
        {
        }

        internal CandidateEducation(
            Guid candidateProfileId,
            string institutionName,
            string degree,
            string? fieldOfStudy,
            DateOnly startDate,
            DateOnly? endDate,
            string? gradeOrGpa,
            string? description,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = Guid.NewGuid();
            CandidateProfileId = candidateProfileId;
            InstitutionName = institutionName;
            Degree = degree;
            FieldOfStudy = fieldOfStudy;
            StartDate = startDate;
            EndDate = endDate;
            GradeOrGpa = gradeOrGpa;
            Description = description;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> CandidateProfile (OnDelete: Cascade)
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public string InstitutionName { get; private set; } = null!;
        public string Degree { get; private set; } = null!;
        public string? FieldOfStudy { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly? EndDate { get; private set; }
        public string? GradeOrGpa { get; private set; }
        public string? Description { get; private set; }

        public void Update(
            string institutionName,
            string degree,
            string? fieldOfStudy,
            DateOnly startDate,
            DateOnly? endDate,
            string? gradeOrGpa,
            string? description,
            string actor,
            string? ipAddress = null)
        {
            InstitutionName = institutionName;
            Degree = degree;
            FieldOfStudy = fieldOfStudy;
            StartDate = startDate;
            EndDate = endDate;
            GradeOrGpa = gradeOrGpa;
            Description = description;
            MarkUpdated(actor, ipAddress);
        }
    }
}
