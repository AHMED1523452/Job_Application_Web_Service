using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class VerificationCode
    {
        private VerificationCode()
        {
        }

        internal VerificationCode(
            Guid userId,
            string email,
            string codeHash,
            VerificationCodePurpose purpose,
            DateTime expiresAt,
            DateTime createdAt)
        {
            UserId = userId;
            Email = email;
            CodeHash = codeHash;
            Purpose = purpose;
            ExpiresAt = expiresAt;
            CreatedAt = createdAt;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        [Required(ErrorMessage = "Email field is required. ")]
        public string Email { get; private set; } = null!;

        public string CodeHash { get; private set; } = null!;

        public VerificationCodePurpose Purpose { get; private set; }

        public DateTime ExpiresAt { get; private set; }

        public bool IsUsed { get; private set; }

        public DateTime? UsedAt { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public void MarkAsUsed(DateTime usedAt)
        {
            IsUsed = true;
            UsedAt = usedAt;
        }
    }
}
