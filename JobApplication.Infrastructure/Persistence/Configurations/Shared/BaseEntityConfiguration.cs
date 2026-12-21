using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations.Shared;

public abstract class BaseEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : baseClass
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.Property(entity => entity.IsActive).HasDefaultValue(true);
        builder.Property(entity => entity.IsArchived).HasDefaultValue(false);
        builder.Property(entity => entity.IsDeleted).HasDefaultValue(false);
        builder.Property(entity => entity.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(entity => entity.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.Property(entity => entity.CreatedBy)
            .HasMaxLength(ModelConstants.Common.CreatedByMaxLength)
            .IsRequired()
            .HasDefaultValue("System");

        builder.Property(entity => entity.UpdatedBy)
            .HasMaxLength(ModelConstants.Common.CreatedByMaxLength)
            .IsRequired()
            .HasDefaultValue("System");

        builder.Property(entity => entity.DeletedBy).HasMaxLength(ModelConstants.Common.CreatedByMaxLength);
        builder.Property(entity => entity.CreatedByIp).HasMaxLength(ModelConstants.Common.IpAddressMaxLength);
        builder.Property(entity => entity.UpdatedByIp).HasMaxLength(ModelConstants.Common.IpAddressMaxLength);
        builder.Property(entity => entity.DeletedByIp).HasMaxLength(ModelConstants.Common.IpAddressMaxLength);

        builder.Property(entity => entity.RowVersion).IsRowVersion();

        builder.HasIndex(entity => entity.IsDeleted);
    }
}
