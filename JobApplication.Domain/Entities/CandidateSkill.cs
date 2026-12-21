using System.ComponentModel.DataAnnotations;

namespace JobApplication.Domain.Entities
{
    public class CandidateSkill : baseClass
    {
        private CandidateSkill()
        {
        }

        internal CandidateSkill(
            Guid candidateProfileId,
            Guid skillId,
            SkillProficiencyLevel proficiencyLevel,
            int? yearsOfExperience,
            string actor,
            string? ipAddress = null)
            : base(actor, ipAddress)
        {
            Id = $"{candidateProfileId:N}:{skillId:N}";
            CandidateProfileId = candidateProfileId;
            SkillId = skillId;
            ProficiencyLevel = proficiencyLevel;
            YearsOfExperience = yearsOfExperience;
        }

        //. The Primary key must be the CandidateProfileId +  Skill Id 
        [Key]
        public string Id { get; private set; } = null!;

        public Guid CandidateProfileId { get; private set; }
        public CandidateProfile CandidateProfile { get; private set; } = null!;

        public Guid SkillId { get; private set; }
        public Skill Skill { get; private set; } = null!;

        public SkillProficiencyLevel ProficiencyLevel { get; private set; }

        public int? YearsOfExperience { get; private set; }

        public void Update(
            SkillProficiencyLevel proficiencyLevel,
            int? yearsOfExperience,
            string actor,
            string? ipAddress = null)
        {
            ProficiencyLevel = proficiencyLevel;
            YearsOfExperience = yearsOfExperience;
            MarkUpdated(actor, ipAddress);
        }
    }
}
