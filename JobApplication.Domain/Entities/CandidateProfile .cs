using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateProfile : baseClass
    {
        private CandidateProfile()
        {
        }

        internal CandidateProfile(
            Guid userId,
            string? title,
            string? description,
            int? yearsOfExperience,
            string? location,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress, true)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Title = title;
            Description = description;
            YearsOfExperience = yearsOfExperience;
            Location = location;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string? Title { get; private set; }

        public string? Description { get; private set; }

        public int? YearsOfExperience { get; private set; }

        public string? Location { get; private set; }

        public Guid? ProfileImageId { get; private set; }

        public MediaFile? ProfileImage { get; private set; }
        public CandidatePreference? Preference { get; private set; }

        public ICollection<CandidateSkill> Skills { get; private set; }
            = new List<CandidateSkill>();

        public ICollection<CandidateCVs> CVs { get; private set; }
            = new List<CandidateCVs>();

        public ICollection<JobApplications> Applications { get; private set; }
            = new List<JobApplications>();

        public ICollection<JobRecommendation> JobRecommendations { get; private set; }
            = new List<JobRecommendation>();

        public ICollection<CandidateRecommendation> CandidateRecommendations { get; private set; }
            = new List<CandidateRecommendation>();

        public ICollection<CandidateExperience> experiences { get; private set; }
            = new List<CandidateExperience>();

        public ICollection<CandidateEducation> educations { get; private set; }
            = new List<CandidateEducation>();

        public ICollection<CandidateCertification> certifications { get; private set; }
            = new List<CandidateCertification>();

        public ICollection<SavedJobs> savedJobs { get; private set; }
            = new List<SavedJobs>();

        public void UpdateDetails(
            string? title,
            string? description,
            int? yearsOfExperience,
            string? location,
            string actor,
            string? ipAddress = null)
        {
            Title = title;
            Description = description;
            YearsOfExperience = yearsOfExperience;
            Location = location;
            MarkUpdated(actor, ipAddress);
        }

        public void SetProfileImage(MediaFile? profileImage)
        {
            ProfileImage = profileImage;
            ProfileImageId = profileImage?.MediaFileID;
        }

        public void SetPreference(CandidatePreference? preference)
        {
            Preference = preference;
        }

        public void Archive(string actor, string? ipAddress = null)
        {
            MarkArchived(actor, ipAddress);
            MarkDeleted(actor, ipAddress);
        }
    }
}
