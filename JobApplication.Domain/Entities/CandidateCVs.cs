using JobApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateCVs
    {
        private CandidateCVs()
        {
        }

        internal CandidateCVs(
            Guid candidateProfileId,
            string originalFileName,
            string storagePath,
            string contentType,
            long fileSize,
            string? fileHash)
        {
            Id = Guid.NewGuid();
            CandidateProfileId = candidateProfileId;
            OriginalFileName = originalFileName;
            StoragePath = storagePath;
            ContentType = contentType;
            FileSize = fileSize;
            FileHash = fileHash;
            //. The CV is stored as Processing: its text will be extracted by the background job.
            ProcessingStatus = CvProcesssingStatus.Processing;
            UploadedAtUtc = DateTime.UtcNow;
            ProcessedAtUtc = null;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public string OriginalFileName { get; private set; } = null!;

        public string StoragePath { get; private set; } = null!;

        public string ContentType { get; private set; } = null!;

        public long FileSize { get; private set; }

        public CvProcesssingStatus ProcessingStatus { get; private set; }

        public DateTime UploadedAtUtc { get; private set; }

        public DateTime? ProcessedAtUtc { get; private set; }

        public string? FileHash { get; private set; }

        /// <summary>1:1 extraction record; null-safe consumers should check its Status, not assume text.</summary>
        public CandidateCvExtraction? Extraction { get; private set; }

        public ICollection<JobApplications> Applications { get; private set; }
            = new List<JobApplications>();

        public void AttachExtraction(CandidateCvExtraction extraction)
        {
            Extraction = extraction;
        }

        public void MarkAsProcessed()
        {
            ProcessingStatus = CvProcesssingStatus.Processed;
            ProcessedAtUtc = DateTime.UtcNow;
        }

        public void MarkAsFailed()
        {
            ProcessingStatus = CvProcesssingStatus.Failed;
        }
    }
}
