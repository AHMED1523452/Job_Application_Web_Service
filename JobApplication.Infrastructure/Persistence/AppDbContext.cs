using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobApplication.Infrastructure.Persistence
{
    public class AppDbContext
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<JobApplication.Domain.Entities.JobApplications> jobApplications { get; set; }
        public DbSet<Jobs> Jobs { get; set; }
        public DbSet<CandidateProfile> candidates { get; set; }
        public DbSet<RefreshToken> refreshTokens { get; set; }
        public DbSet<JobApplication.Domain.Entities.VerificationCode> VerificationCodes { get; set; }
        public DbSet<HrProfile> HrProfiles { get; set; }
        public DbSet<JobCategory> JobCategories { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<SkillCategory> SkillCategories { get; set; }
        public DbSet<JobRequirements> JobRequirements { get; set; }
        public DbSet<RequirementMatch> RequirementMatches { get; set; }
        public DbSet<AtsAnalysis> AtsAnalyses { get; set; }
        public DbSet<CandidateCVs> CandidateCVs { get; set; }
        public DbSet<CandidateCvExtraction> CandidateCvExtractions { get; set; }
        public DbSet<CandidateSkill> CandidateSkills { get; set; }
        public DbSet<ChatParticipant> ChatParticipants { get; set; }
        public DbSet<IdempotencyRecord> records { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
