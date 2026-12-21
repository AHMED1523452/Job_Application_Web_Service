using JobApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class JobApplications : baseClass
    {
        private JobApplications()
        {
        }

        internal JobApplications(
            Guid jobId,
            Guid candidateProfileId,
            Guid candidateCvId,
            string? coverLetter,
            JobApplicationStatus status,
            DateTime appliedAtUtc,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress, true)
        {
            Id = Guid.NewGuid();
            JobId = jobId;
            CandidateProfileId = candidateProfileId;
            CandidateCvId = candidateCvId;
            CoverLetter = coverLetter;
            Status = status;
            AppliedAtUtc = appliedAtUtc;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid JobId { get; private set; }
        public Jobs Job { get; private set; } = null!;

        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public Guid CandidateCvId { get; private set; }
        public CandidateCVs CandidateCv { get; private set; } = null!;

        public JobApplicationStatus Status { get; private set; }

        public DateTime AppliedAtUtc { get; private set; }

        public DateTime? ReviewedAtUtc { get; private set; }

        public string? RejectionReason { get; private set; }
        public string? CoverLetter { get; private set; }

        public AtsAnalysis? AtsAnalysis { get; private set; } //. For relation 1-1

        public ICollection<Chat> Chats { get; private set; } = new List<Chat>();

        public void UpdateCoverLetter(string? coverLetter, string actor, string? ipAddress = null)
        {
            CoverLetter = coverLetter;
            MarkUpdated(actor, ipAddress);
        }

        public void ChangeStatus(
            JobApplicationStatus status,
            string? rejectionReason,
            DateTime reviewedAtUtc,
            string actor,
            string? ipAddress = null)
        {
            Status = status;
            RejectionReason = status == JobApplicationStatus.Rejected ? rejectionReason : null;
            ReviewedAtUtc = reviewedAtUtc;
            MarkUpdated(actor, ipAddress);
        }

        public void Cancel(string actor, string? ipAddress = null)
        {
            Status = JobApplicationStatus.Cancelled;
            SetActive(false);
            MarkUpdated(actor, ipAddress);
        }

        public void Close(string actor, string? ipAddress = null)
        {
            Status = JobApplicationStatus.Closed;
            SetActive(false);
            MarkUpdated(actor, ipAddress);
        }
    }
}
