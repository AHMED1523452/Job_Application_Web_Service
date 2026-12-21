using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Identity;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class HrProfileConfiguration : BaseEntityConfiguration<HrProfile>
{
    public override void Configure(EntityTypeBuilder<HrProfile> builder)
    {
        base.Configure(builder);

        builder.HasKey(profile => profile.Id);

        builder.Property(profile => profile.Name)
            .HasMaxLength(ModelConstants.HrProfiles.NameMaxLength)
            .IsRequired();

        builder.Property(profile => profile.Address)
            .HasMaxLength(ModelConstants.HrProfiles.AddressMaxLength);

        builder.Property(profile => profile.CompanyName)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyNameMaxLength)
            .IsRequired();

        builder.Property(profile => profile.CompanyDescription)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyDescriptionMaxLength);

        builder.Property(profile => profile.CompanyWebsite)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyWebsiteMaxLength);

        builder.Property(profile => profile.CompanyLogoPath)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyLogoPathMaxLength);

        builder.Property(profile => profile.CompanyIndustry)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyIndustryMaxLength);

        builder.Property(profile => profile.CompanySize)
            .HasMaxLength(ModelConstants.HrProfiles.CompanySizeMaxLength);

        builder.Property(profile => profile.CompanyLocation)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyLocationMaxLength);

        builder.Property(profile => profile.CompanyType)
            .HasMaxLength(ModelConstants.HrProfiles.CompanyTypeMaxLength);

        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<HrProfile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(profile => profile.UserId)
            .IsUnique()
            .HasDatabaseName("UX_HrProfiles_UserId");

        builder.HasIndex(profile => profile.CompanyName)
            .HasDatabaseName("IX_HrProfiles_CompanyName");
    }
}
