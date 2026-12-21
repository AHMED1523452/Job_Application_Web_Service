namespace JobApplication.Domain.Entities
{
    /// <summary>
    /// the number of guests that viewed this job now or viewed already 
    ///                 using the header and that's meaning that should be authenticated or signned in
    /// </summary>
    public class JobView
    {
        private JobView()
        {
        }

        internal JobView(Guid jobId, Guid? userId, DateTime viewedAt, string? ipAddress, string? userAgent)
        {
            JobId = jobId;
            UserId = userId;
            ViewedAt = viewedAt;
            IpAddress = ipAddress;
            UserAgent = userAgent;
        }

        public Guid Id { get; private set; }

        // FK -> Job (OnDelete: Cascade)
        public Guid JobId { get; private set; }
        public Jobs Job { get; private set; } = null!;

        // FK -> ApplicationUser (OnDelete: SetNull, nullable for anonymous views)
        public Guid? UserId { get; private set; }

        public DateTime ViewedAt { get; private set; }
        public string? IpAddress { get; private set; }
        public string? UserAgent { get; private set; }
    }
}
