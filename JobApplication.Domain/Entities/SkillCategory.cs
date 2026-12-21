using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class SkillCategory
    {
        private SkillCategory()
        {
        }

        internal SkillCategory(string name, string? description, bool isActive, long id = 0)
        {
            Id = id;
            Name = name;
            Description = description;
            IsActive = isActive;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; private set; }

        public string Name { get; private set; } = null!;

        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        public ICollection<Skill> Skills { get; private set; } = [];

        public void Rename(string name, string? description)
        {
            Name = name;
            Description = description;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
