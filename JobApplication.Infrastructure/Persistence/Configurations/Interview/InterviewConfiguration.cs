using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class InterviewConfiguration : BaseEntityConfiguration<Interview>
{
    public override void Configure(EntityTypeBuilder<Interview> builder)
    {
        base.Configure(builder);

        builder.HasKey(interview => interview.Id);

        builder.Property(interview => interview.Location)
            .HasMaxLength(ModelConstants.Interviews.LocationMaxLength);

        builder.Property(interview => interview.Notes)
            .HasMaxLength(ModelConstants.Interviews.NotesMaxLength);

        builder.HasOne(interview => interview.JobApplication)
            .WithMany()
            .HasForeignKey(interview => interview.JobApplicationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(interview => interview.InterviewerHrProfile)
            .WithMany()
            .HasForeignKey(interview => interview.InterviewerHrProfileId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(interview => new { interview.JobApplicationId, interview.ScheduledAt })
            .HasDatabaseName("IX_Interviews_JobApplicationId_ScheduledAt");

        builder.HasIndex(interview => interview.InterviewerHrProfileId)
            .HasDatabaseName("IX_Interviews_InterviewerHrProfileId");
    }
}
