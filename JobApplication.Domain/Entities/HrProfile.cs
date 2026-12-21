using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class HrProfile : baseClass
    {
        private HrProfile()
        {
        }

        internal HrProfile(
            Guid userId,
            string name,
            string? address,
            string companyName,
            string? companyDescription,
            string? companyWebsite,
            string? companyIndustry,
            string? companySize,
            string? companyLocation,
            string? companyType,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            UserId = userId;
            Name = name;
            Address = address;
            CompanyName = companyName;
            CompanyDescription = companyDescription;
            CompanyWebsite = companyWebsite;
            CompanyIndustry = companyIndustry;
            CompanySize = companySize;
            CompanyLocation = companyLocation;
            CompanyType = companyType;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        // HR Information
        public string Name { get; private set; } = null!;
        public string? Address { get; private set; }

        // Company Information
        public string CompanyName { get; private set; } = null!;
        public string? CompanyDescription { get; private set; }
        public string? CompanyWebsite { get; private set; }
        public string? CompanyLogoPath { get; private set; }
        public string? CompanyIndustry { get; private set; }
        public string? CompanySize { get; private set; }
        public string? CompanyLocation { get; private set; }
        public string? CompanyType { get; private set; }

        public ICollection<Jobs> Jobs { get; private set; } = new List<Jobs>();

        public void UpdateDetails(
            string name,
            string? address,
            string companyName,
            string? companyDescription,
            string? companyWebsite,
            string? companyIndustry,
            string? companySize,
            string? companyLocation,
            string? companyType,
            string actor,
            string? ipAddress = null)
        {
            Name = name;
            Address = address;
            CompanyName = companyName;
            CompanyDescription = companyDescription;
            CompanyWebsite = companyWebsite;
            CompanyIndustry = companyIndustry;
            CompanySize = companySize;
            CompanyLocation = companyLocation;
            CompanyType = companyType;
            MarkUpdated(actor, ipAddress);
        }

        public void UpdateCompanyLogo(string companyLogoPath, string actor, string? ipAddress = null)
        {
            CompanyLogoPath = companyLogoPath;
            MarkUpdated(actor, ipAddress);
        }
    }
}
