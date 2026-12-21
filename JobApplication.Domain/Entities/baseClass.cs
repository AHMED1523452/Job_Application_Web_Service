namespace JobApplication.Domain.Entities
{
    public class baseClass
    {
        protected baseClass()
        {
        }

        protected baseClass(string actor, string? ipAddress = null, bool isActive = true)
        {
            var now = DateTime.UtcNow;
            IsActive = isActive;
            CreatedAt = now;
            UpdatedAt = now;
            CreatedBy = string.IsNullOrWhiteSpace(actor) ? "System" : actor;
            UpdatedBy = CreatedBy;
            CreatedByIp = ipAddress;
            UpdatedByIp = ipAddress;
        }

        public bool IsActive { get; private set; } = true;
        public bool IsArchived { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; private set; }
        public string CreatedBy { get; private set; } = "System";
        public string UpdatedBy { get; private set; } = "System";
        public string? DeletedBy { get; private set; }
        public string? CreatedByIp { get; private set; }
        public string? UpdatedByIp { get; private set; }
        public string? DeletedByIp { get; private set; }
        public byte[] RowVersion { get; private set; } = [];

        public void MarkUpdated(string actor, string? ipAddress = null)
        {
            UpdatedAt = DateTime.UtcNow;
            UpdatedBy = string.IsNullOrWhiteSpace(actor) ? "System" : actor;
            UpdatedByIp = ipAddress;
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
        }

        public void MarkArchived(string actor, string? ipAddress = null)
        {
            IsArchived = true;
            IsActive = false;
            MarkUpdated(actor, ipAddress);
        }

        public void MarkDeleted(string actor, string? ipAddress = null)
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            DeletedBy = string.IsNullOrWhiteSpace(actor) ? "System" : actor;
            DeletedByIp = ipAddress;
            MarkUpdated(actor, ipAddress);
        }
    }
}
