using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class VerificationCodeConfiguration : IEntityTypeConfiguration<VerificationCode>
{
    public void Configure(EntityTypeBuilder<VerificationCode> builder)
    {
        builder.HasKey(code => code.Id);

        builder.Property(code => code.Email)
            .HasMaxLength(ModelConstants.VerificationCodes.EmailMaxLength)
            .IsRequired();

        builder.Property(code => code.CodeHash)
            .HasMaxLength(ModelConstants.VerificationCodes.CodeHashMaxLength)
            .IsRequired();

        builder.Property(code => code.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(code => new { code.Email, code.Purpose, code.IsUsed })
            .HasDatabaseName("IX_VerificationCodes_Email_Purpose_IsUsed");

        builder.HasIndex(code => new { code.UserId, code.Purpose })
            .HasDatabaseName("IX_VerificationCodes_UserId_Purpose");

        builder.HasIndex(code => code.ExpiresAt)
            .HasDatabaseName("IX_VerificationCodes_ExpiresAt");
    }
}
