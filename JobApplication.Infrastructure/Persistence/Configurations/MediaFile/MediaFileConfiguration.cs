using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Infrastructure.Persistence.Configurations.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class MediaFileConfiguration : BaseEntityConfiguration<MediaFile>
{
    public override void Configure(EntityTypeBuilder<MediaFile> builder)
    {
        base.Configure(builder);

        builder.HasKey(file => file.MediaFileID);

        builder.Property(file => file.FileName)
            .HasMaxLength(ModelConstants.MediaFiles.FileNameMaxLength)
            .IsRequired();

        builder.Property(file => file.StoragePath)
            .HasMaxLength(ModelConstants.MediaFiles.StoragePathMaxLength)
            .IsRequired();

        builder.Property(file => file.ContentType)
            .HasMaxLength(ModelConstants.MediaFiles.ContentTypeMaxLength)
            .IsRequired();

        builder.Property(file => file.FileExtension)
            .HasMaxLength(ModelConstants.MediaFiles.FileExtensionMaxLength)
            .IsRequired();

        builder.Property(file => file.FileHash)
            .HasMaxLength(ModelConstants.MediaFiles.FileHashMaxLength);

        builder.HasIndex(file => file.FileHash)
            .HasDatabaseName("IX_MediaFiles_FileHash");
    }
}
