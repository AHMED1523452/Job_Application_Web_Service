using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidatePreference : baseClass
    {
        private CandidatePreference()
        {
        }

        internal CandidatePreference(
            Guid candidateProfileId,
            decimal? minimumMatchScore,
            string? preferredLocation,
            bool remoteOnly,
            int? minimumYearsOfExperience,
            int? maximumYearsOfExperience,
            bool notificationEnabled,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = Guid.NewGuid();
            CandidateProfileId = candidateProfileId;
            MinimumMatchScore = minimumMatchScore;
            PreferredLocation = preferredLocation;
            RemoteOnly = remoteOnly;
            MinimumYearsOfExperience = minimumYearsOfExperience;
            MaximumYearsOfExperience = maximumYearsOfExperience;
            NotificationEnabled = notificationEnabled;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid CandidateProfileId { get; private set; }

        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public decimal? MinimumMatchScore { get; private set; }

        public string? PreferredLocation { get; private set; }

        public bool RemoteOnly { get; private set; }

        public int? MinimumYearsOfExperience { get; private set; }

        public int? MaximumYearsOfExperience { get; private set; }

        public bool NotificationEnabled { get; private set; }

        public void Update(
            decimal? minimumMatchScore,
            string? preferredLocation,
            bool remoteOnly,
            int? minimumYearsOfExperience,
            int? maximumYearsOfExperience,
            bool notificationEnabled,
            string actor,
            string? ipAddress = null)
        {
            MinimumMatchScore = minimumMatchScore;
            PreferredLocation = preferredLocation;
            RemoteOnly = remoteOnly;
            MinimumYearsOfExperience = minimumYearsOfExperience;
            MaximumYearsOfExperience = maximumYearsOfExperience;
            NotificationEnabled = notificationEnabled;
            MarkUpdated(actor, ipAddress);
        }
    }
}
