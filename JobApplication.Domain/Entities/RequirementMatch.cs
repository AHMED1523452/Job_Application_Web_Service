using JobApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class RequirementMatch : baseClass
    {
        private RequirementMatch()
        {
        }

        internal RequirementMatch(
            Guid atsAnalysisId,
            Guid jobRequirementId,
            MatchResult result,
            decimal score,
            string? evidence,
            string? reason,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = Guid.NewGuid();
            AtsAnalysisId = atsAnalysisId;
            JobRequirementId = jobRequirementId;
            Result = result;
            Score = score;
            Evidence = evidence;
            Reason = reason;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid AtsAnalysisId { get; private set; }
        public AtsAnalysis AtsAnalysis { get; private set; } = null!;

        public Guid JobRequirementId { get; private set; }
        public JobRequirements JobRequirement { get; private set; } = null!;

        public MatchResult Result { get; private set; }

        public decimal Score { get; private set; }

        public string? Evidence { get; private set; }

        public string? Reason { get; private set; }
    }
}
