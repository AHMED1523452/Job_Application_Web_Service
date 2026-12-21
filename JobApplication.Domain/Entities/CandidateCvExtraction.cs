using JobApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    /// <summary>
    /// Holds the result of the background text-extraction process for one uploaded CV.
    /// Keeping extraction data in its own table means a pending or failed extraction can
    /// never surface as a silent null on the CV row itself.
    /// </summary>
    public class CandidateCvExtraction
    {
        private CandidateCvExtraction()
        {
        }

        internal CandidateCvExtraction(
            Guid candidateCvId,
            CvExtractionStatus status,
            string? extractedText,
            string? errorMessage,
            DateTime? completedAtUtc)
        {
            Id = Guid.NewGuid();
            CandidateCvId = candidateCvId;
            Status = status;
            ExtractedText = extractedText;
            ErrorMessage = errorMessage;
            CreatedAtUtc = DateTime.UtcNow;
            CompletedAtUtc = completedAtUtc;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid CandidateCvId { get; private set; }
        public CandidateCVs CandidateCv { get; private set; } = null!;

        public CvExtractionStatus Status { get; private set; }

        public string? ExtractedText { get; private set; }

        /// <summary>Reason the extraction failed, readable by consumers instead of a null reference.</summary>
        public string? ErrorMessage { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? CompletedAtUtc { get; private set; }

        public void MarkProcessing()
        {
            Status = CvExtractionStatus.Processing;
            ErrorMessage = null;
        }

        public void Complete(string? extractedText)
        {
            ExtractedText = extractedText;
            Status = CvExtractionStatus.Completed;
            CompletedAtUtc = DateTime.UtcNow;
        }

        public void Fail(string errorMessage)
        {
            Status = CvExtractionStatus.Failed;
            ErrorMessage = errorMessage;
            CompletedAtUtc = DateTime.UtcNow;
        }
    }
}
