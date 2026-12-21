using System.ComponentModel.DataAnnotations.Schema;
using JobApplication.Domain.Enums;

namespace JobApplication.Domain.Entities
{
    public class AtsAnalysis : baseClass
    {
        private AtsAnalysis()
        {
        }

        internal AtsAnalysis(
            Guid jobApplicationId,
            decimal atsScore,
            decimal requirementsScore,
            decimal finalScore,
            AtsDescision decision,
            int totalRequirementsCount,
            int matchedRequirementsCount,
            int missingRequirementsCount,
            DateTime analyzedAtUtc,
            string actor,
            string? ipAddress)
            : base(actor, ipAddress)
        {
            JobApplicationId = jobApplicationId;
            AtsScore = atsScore;
            RequirementsScore = requirementsScore;
            FinalScore = finalScore;
            Decision = decision;
            TotalRequirementsCount = totalRequirementsCount;
            MatchedRequirementsCount = matchedRequirementsCount;
            MissingRequirementsCount = missingRequirementsCount;
            AnalyzedAtUtc = analyzedAtUtc;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid JobApplicationId { get; private set; }
        public JobApplications JobApplication { get; private set; } = null!;

        public decimal AtsScore { get; private set; }

        public decimal RequirementsScore { get; private set; }

        public decimal FinalScore { get; private set; }

        /// <summary>
        /// default value --> pending 
        /// after Analysis --> Recommended or not recommended
        /// </summary>
        public AtsDescision Decision { get; private set; }

        public int TotalRequirementsCount { get; private set; }
        public int MatchedRequirementsCount { get; private set; }
        public int MissingRequirementsCount { get; private set; }

        public DateTime AnalyzedAtUtc { get; private set; }

        public ICollection<RequirementMatch> RequirementMatches { get; private set; }
            = new List<RequirementMatch>();
    }
}
