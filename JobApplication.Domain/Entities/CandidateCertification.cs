using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class CandidateCertification : baseClass
    {
        private CandidateCertification()
        {
        }

        internal CandidateCertification(
            Guid candidateProfileId,
            string name,
            string issuingOrganization,
            DateOnly issueDate,
            DateOnly? expirationDate,
            string? credentialId,
            string? credentialUrl,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = Guid.NewGuid();
            CandidateProfileId = candidateProfileId;
            Name = name;
            IssuingOrganization = issuingOrganization;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            CredentialId = credentialId;
            CredentialUrl = credentialUrl;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> CandidateProfile (OnDelete: Cascade)
        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public string Name { get; private set; } = null!;
        public string IssuingOrganization { get; private set; } = null!;
        public DateOnly IssueDate { get; private set; }
        public DateOnly? ExpirationDate { get; private set; }
        public string? CredentialId { get; private set; }
        public string? CredentialUrl { get; private set; }

        public void Update(
            string name,
            string issuingOrganization,
            DateOnly issueDate,
            DateOnly? expirationDate,
            string? credentialId,
            string? credentialUrl,
            string actor,
            string? ipAddress = null)
        {
            Name = name;
            IssuingOrganization = issuingOrganization;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            CredentialId = credentialId;
            CredentialUrl = credentialUrl;
            MarkUpdated(actor, ipAddress);
        }
    }
}
