namespace JobApplication.Domain.Entities
{
    public class SavedJobs
    {
        private SavedJobs()
        {
        }

        internal SavedJobs(Guid candidateProfileId, Guid jobId, DateTime savedAt, string? notes)
        {
            CandidateProfileId = candidateProfileId;
            JobId = jobId;
            SavedAt = savedAt;
            Notes = notes;
        }

        public Guid Id { get; private set; }

        // FK -> CandidateProfile (OnDelete: Cascade)
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        // FK -> Job (OnDelete: Cascade)
        public Guid JobId { get; private set; }
        public Jobs Job { get; private set; } = null!;

        public DateTime SavedAt { get; private set; }
        public string? Notes { get; private set; }

        public void UpdateNotes(string? notes)
        {
            Notes = notes;
        }
    }
}
