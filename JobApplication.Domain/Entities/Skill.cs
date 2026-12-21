using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class Skill : baseClass
    {
        private Skill()
        {
        }

        internal Skill(
            string name,
            string? description,
            long? skillCategoryId,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Name = name.Trim();
            NormalizedName = name.Trim().ToUpperInvariant();
            Description = description;
            SkillCategoryId = skillCategoryId;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        public string Name { get; private set; } = null!;

        public string NormalizedName { get; private set; } = null!;

        public string? Description { get; private set; }

        public long? SkillCategoryId { get; private set; }

        [ForeignKey("SkillCategoryId")]
        public SkillCategory SkillCategory { get; private set; } = null!;

        public ICollection<CandidateSkill> CandidateSkills { get; private set; }
            = new List<CandidateSkill>();

        public void Update(
            string name,
            string? description,
            long? skillCategoryId,
            string actor,
            string? ipAddress = null)
        {
            Name = name.Trim();
            NormalizedName = name.Trim().ToUpperInvariant();
            Description = description;
            SkillCategoryId = skillCategoryId;
            MarkUpdated(actor, ipAddress);
        }
    }
}
