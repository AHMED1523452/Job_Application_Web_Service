using JobApplication.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class JobRequirements : baseClass
    {
        private JobRequirements()
        {
        }

        internal JobRequirements(
            Guid jobId,
            Guid? skillId,
            RequirementTypes requirementType,
            string name,
            string? description,
            bool isRequired,
            decimal weight,
            string? expectedValue,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = Guid.NewGuid();
            JobId = jobId;
            SkillId = skillId;
            RequirementType = requirementType;
            Name = name;
            Description = description;
            IsRequired = isRequired;
            Weight = weight;
            ExpectedValue = expectedValue;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public Guid JobId { get; private set; }

        public Jobs Job { get; private set; } = null!;

        public Guid? SkillId { get; private set; }
        public Skill? Skill { get; private set; }

        public RequirementTypes RequirementType { get; private set; }

        public string Name { get; private set; } = null!;

        public string? Description { get; private set; }

        public bool IsRequired { get; private set; }

        public decimal Weight { get; private set; }

        public string? ExpectedValue { get; private set; }

        public ICollection<RequirementMatch> RequirementMatches { get; private set; }
            = new List<RequirementMatch>();
    }
}
