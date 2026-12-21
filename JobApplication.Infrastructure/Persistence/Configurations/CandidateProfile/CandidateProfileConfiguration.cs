using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class CandidateProfileConfiguration : BaseEntityConfiguration<CandidateProfile>
{
    public override void Configure(EntityTypeBuilder<CandidateProfile> builder)
    {
        base.Configure(builder);

        builder.HasKey(profile => profile.Id);

        builder.Property(profile => profile.Title)
            .HasMaxLength(ModelConstants.CandidateProfiles.TitleMaxLength);

        builder.Property(profile => profile.Description)
            .HasMaxLength(ModelConstants.CandidateProfiles.DescriptionMaxLength);

        builder.Property(profile => profile.Location)
            .HasMaxLength(ModelConstants.CandidateProfiles.LocationMaxLength);

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<CandidateProfile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(profile => profile.ProfileImage)
            .WithMany()
            .HasForeignKey(profile => profile.ProfileImageId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(profile => profile.Preference)
            .WithOne(preference => preference.CandidateProfile)
            .HasForeignKey<CandidatePreference>(preference => preference.CandidateProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(profile => profile.UserId)
            .IsUnique()
            .HasDatabaseName("UX_CandidateProfiles_UserId");

        builder.HasIndex(profile => profile.Location)
            .HasDatabaseName("IX_CandidateProfiles_Location");
    }
}
