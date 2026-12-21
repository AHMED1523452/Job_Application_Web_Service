
namespace JobApplication.Infrastructure.Settings
{
    public class SMTPOptions
    {
        public static string SectionName = "SMTP";
        public string Password { get; set;  }
        public string FromName { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }
        public string User { get; set; }

    }
}
