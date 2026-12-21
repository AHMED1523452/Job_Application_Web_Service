using System.ComponentModel.DataAnnotations.Schema;
using JobApplication.Domain.Enums;

namespace JobApplication.Domain.Entities
{
    public class Interview : baseClass
    {
        private Interview()
        {
        }

        internal Interview(
            Guid jobApplicationId,
            Guid? interviewerHrProfileId,
            DateTime scheduledAt,
            int durationMinutes,
            InterviewType type,
            string? location,
            InterviewStatus status,
            string? notes,
            string actor,
            string? ipAddress)
            : base(actor, ipAddress)
        {
            JobApplicationId = jobApplicationId;
            InterviewerHrProfileId = interviewerHrProfileId;
            ScheduledAt = scheduledAt;
            DurationMinutes = durationMinutes;
            Type = type;
            Location = location;
            Status = status;
            Notes = notes;
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        // FK -> JobApplication (OnDelete: Cascade)
        public Guid JobApplicationId { get; private set; }
        public JobApplications JobApplication { get; private set; } = null!;

        // FK -> HrProfile (interviewer) (OnDelete: SetNull, nullable)
        public Guid? InterviewerHrProfileId { get; private set; }
        public HrProfile? InterviewerHrProfile { get; private set; }

        public DateTime ScheduledAt { get; private set; }
        public int DurationMinutes { get; private set; }
        public InterviewType Type { get; private set; }
        public string? Location { get; private set; }
        public InterviewStatus Status { get; private set; }
        public string? Notes { get; private set; }

        public void Reschedule(DateTime scheduledAt, int durationMinutes, string actor, string? ipAddress = null)
        {
            ScheduledAt = scheduledAt;
            DurationMinutes = durationMinutes;
            MarkUpdated(actor, ipAddress);
        }

        public void ChangeStatus(InterviewStatus status)
        {
            Status = status;
        }
    }
}
