namespace JobApplication.Domain.Entities
{
    public class IdempotencyRecord
    {
        private IdempotencyRecord()
        {
        }

        internal IdempotencyRecord(string key, string requestHash, string status, DateTime createdAt)
        {
            Key = key;
            RequestHash = requestHash;
            Status = status;
            CreatedAt = createdAt;
        }

        public string Key { get; private set; } = default!;
        public string RequestHash { get; private set; } = default!;
        public string Status { get; private set; } = "Processing";
        public int? ResponseCode { get; private set; }
        public string? ResponseBody { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public void Complete(int? responseCode, string? responseBody)
        {
            Status = "Completed";
            ResponseCode = responseCode;
            ResponseBody = responseBody;
        }

        public void Fail()
        {
            Status = "Failed";
        }
    }
}
