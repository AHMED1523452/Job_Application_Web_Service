using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobApplication.Domain.Enums;

// System.Drawing removed to avoid ambiguity with NetTopologySuite.Geometries.Point
using NetTopologySuite.Geometries;

namespace JobApplication.Domain.Entities
{
    public class Jobs : baseClass
    {
        private Jobs()
        {
        }

        internal Jobs(
            HrProfile hrProfile,
            JobCategory jobCategory,
            string title,
            string? description,
            string? address,
            string location,
            double? latitude,
            double? longitude,
            Point? locationPoint,
            DateTime? applicationDeadlineUtc,
            EmploymentType employmentType,
            JobStatus jobStatus,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress, jobStatus == JobStatus.Published)
        {
            Id = Guid.NewGuid();
            HrProfileId = hrProfile.Id;
            HrProfile = hrProfile;
            JobCategoryId = jobCategory.Id;
            JobCategory = jobCategory;
            Title = title;
            Description = description;
            Address = address;
            Location = location;
            Latitude = latitude;
            Longitude = longitude;
            LocationPoint = locationPoint;
            ApplicationDeadlineUtc = applicationDeadlineUtc;
            this.employmentType = employmentType;
            this.jobStatus = jobStatus;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        [Required(ErrorMessage = "Title is required"),
                MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; private set; } = null!;
        public string? Description { get; private set; }
        // Human-readable address or place name
        public string? Address { get; private set; }
        // Optional legacy location string (kept for backward compatibility)
        public string Location { get; private set; } = string.Empty;
        // Optional numeric coordinates for simple geo use-cases
        public double? Longitude { get; private set; }
        public double? Latitude { get; private set; }
        public DateTime? ApplicationDeadlineUtc { get; private set; }
        // Spatial point for accurate geospatial queries (NetTopologySuite)
        public Point? LocationPoint { get; private set; }

        public EmploymentType employmentType { get; private set; }
        public JobStatus jobStatus { get; private set; }

        public Guid HrProfileId { get; private set; }
        public HrProfile HrProfile { get; private set; } = null!;

        public Guid JobCategoryId { get; private set; }
        public JobCategory JobCategory { get; private set; } = null!;

        public ICollection<JobRecommendation> JobRecommendations { get; private set; }
            = new List<JobRecommendation>();
        public ICollection<JobRequirements> JobRequirements { get; private set; }
            = new List<JobRequirements>();

        public ICollection<CandidateRecommendation> CandidateRecommendations { get; private set; }
            = new List<CandidateRecommendation>();
        public ICollection<SavedJobs> SavedByCandidates { get; private set; } = new List<SavedJobs>();
        public ICollection<JobView> Views { get; private set; } = new List<JobView>();
        public ICollection<MatchingHistory> MatchingHistories { get; private set; } = new List<MatchingHistory>();

        public ICollection<JobApplications> jobApplications { get; private set; } = new List<JobApplications>();

        public void UpdateDetails(
            JobCategory jobCategory,
            string title,
            string? description,
            string? address,
            string location,
            double? latitude,
            double? longitude,
            Point? locationPoint,
            DateTime? applicationDeadlineUtc,
            EmploymentType employmentType,
            string actor,
            string? ipAddress = null)
        {
            JobCategoryId = jobCategory.Id;
            JobCategory = jobCategory;
            Title = title;
            Description = description;
            Address = address;
            Location = location;
            Latitude = latitude;
            Longitude = longitude;
            LocationPoint = locationPoint;
            ApplicationDeadlineUtc = applicationDeadlineUtc;
            this.employmentType = employmentType;
            MarkUpdated(actor, ipAddress);
        }

        public void ChangeStatus(JobStatus status, string actor, string? ipAddress = null)
        {
            jobStatus = status;
            SetActive(status == JobStatus.Published);
            MarkUpdated(actor, ipAddress);
        }

        public void Cancel(string actor, string? ipAddress = null)
        {
            jobStatus = JobStatus.Cancelled;
            MarkArchived(actor, ipAddress);
        }

        public void CloseAfterDeadline(string actor, string? ipAddress = null)
        {
            jobStatus = JobStatus.Closed;
            SetActive(false);
            MarkUpdated(actor, ipAddress);
        }

        public void AddRequirement(JobRequirements requirement)
        {
            JobRequirements.Add(requirement);
        }

        public void ClearRequirements()
        {
            JobRequirements.Clear();
        }
    }
}
