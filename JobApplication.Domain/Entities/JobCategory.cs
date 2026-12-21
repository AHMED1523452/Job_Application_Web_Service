using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplication.Domain.Entities
{
    public class JobCategory : baseClass
    {
        private JobCategory()
        {
        }

        internal JobCategory(string name, string description, string actor, string? ipAddress)
            : base(actor, ipAddress)
        {
            Name = name;
            Description = description;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public ICollection<Jobs> Jobs { get; private set; } = new List<Jobs>();

        public void Rename(string name, string description, string actor, string? ipAddress = null)
        {
            Name = name;
            Description = description;
            MarkUpdated(actor, ipAddress);
        }
    }
}
