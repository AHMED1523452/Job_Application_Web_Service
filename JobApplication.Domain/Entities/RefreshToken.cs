using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class RefreshToken
    {
        private RefreshToken()
        {
        }

        internal RefreshToken(string tokenHash, DateTime expiresAt, Guid userId)
        {
            TokenHash = tokenHash;
            ExpiresAt = expiresAt;
            UserId = userId;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public string TokenHash { get; private set; } = null!;

        public DateTime ExpiresAt { get; private set; }

        public bool IsRevoked { get; private set; }

        public DateTime? RevokedAt { get; private set; }

        public Guid UserId { get; private set; }

        public void Revoke(DateTime revokedAt)
        {
            IsRevoked = true;
            RevokedAt = revokedAt;
        }
    }
}
