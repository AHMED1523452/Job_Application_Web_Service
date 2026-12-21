using JobApplication.Application.Common.Models;
using JobApplication.Domain.Entities;
using JobApplication.Domain.Factories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobApplication.Infrastructure.Persistence.Configurations;

public sealed class SkillCategoryConfiguration : IEntityTypeConfiguration<SkillCategory>
{
    public void Configure(EntityTypeBuilder<SkillCategory> builder)
    {
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .HasMaxLength(ModelConstants.SkillCategories.NameMaxLength)
            .IsRequired();

        builder.Property(category => category.Description)
            .HasMaxLength(ModelConstants.SkillCategories.DescriptionMaxLength);

        builder.HasIndex(category => category.Name)
            .IsUnique()
            .HasDatabaseName("UX_SkillCategories_Name");

        var factory = new ModelFactory();

        builder.HasData(
            factory.CreateSkillCategory("Programming Languages", "Languages used to write software (e.g., C#, Java, Python)", true, 1),
            factory.CreateSkillCategory("Backend Development", "Server-side development, APIs, and business logic", true, 2),
            factory.CreateSkillCategory("Frontend Development", "Client-side UI/UX and web technologies", true, 3),
            factory.CreateSkillCategory("Database", "Relational and NoSQL databases and data modeling", true, 4),
            factory.CreateSkillCategory("Cloud", "Cloud platforms and services (e.g., Azure, AWS)", true, 5),
            factory.CreateSkillCategory("DevOps", "CI/CD, automation, and infrastructure as code", true, 6),
            factory.CreateSkillCategory("Testing", "Unit, integration, and automated testing practices", true, 7),
            factory.CreateSkillCategory("Security", "Application and infrastructure security practices", true, 8),
            factory.CreateSkillCategory("AI / Machine Learning", "Machine learning, data science and AI-related skills", true, 9),
            factory.CreateSkillCategory("Soft Skills", "Communication, teamwork and other interpersonal skills", true, 10)
        );
    }
}
