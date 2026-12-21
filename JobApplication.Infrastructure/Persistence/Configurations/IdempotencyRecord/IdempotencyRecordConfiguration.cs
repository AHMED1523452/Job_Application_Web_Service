using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.HasKey(record => record.Key)
            .HasName("PK_IdempotencyRecord_Key");

        builder.Property(record => record.Key)
            .HasMaxLength(ModelConstants.IdempotencyRecords.KeyMaxLength);

        builder.Property(record => record.RequestHash)
            .HasMaxLength(ModelConstants.IdempotencyRecords.RequestHashMaxLength)
            .IsRequired();

        builder.Property(record => record.Status)
            .HasMaxLength(ModelConstants.IdempotencyRecords.StatusMaxLength)
            .IsRequired()
            .HasDefaultValue("Processing");

        builder.Property(record => record.ResponseBody)
            .HasMaxLength(ModelConstants.IdempotencyRecords.ResponseBodyMaxLength);

        builder.Property(record => record.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(record => record.CreatedAt)
            .HasDatabaseName("IX_IdempotencyRecords_CreatedAt");
    }
}
