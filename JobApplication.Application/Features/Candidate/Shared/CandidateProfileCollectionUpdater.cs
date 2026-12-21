using JobApplication.Application.Features.Candidate.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Domain.Factories;
using JobApplication.Domain.Entities;

namespace JobApplication.Application.Features.Candidate;

/// <summary>
/// Applies the collection portion of a full candidate-profile update while retaining IDs for existing rows.
///
/// </summary>
internal static class CandidateProfileCollectionUpdater
{
    public static bool RequestReferencesOwnedChildren(CandidateProfile candidate, UpdateCandidateRequestDTO request)
    {
        // Hash sets keep ownership checks constant-time for each submitted child ID.
        var experienceIds = candidate.experiences.Select(item => item.Id).ToHashSet();
        var educationIds = candidate.educations.Select(item => item.Id).ToHashSet();
        var certificationIds = candidate.certifications.Select(item => item.Id).ToHashSet();

        return request.Experiences.All(item => !item.Id.HasValue || experienceIds.Contains(item.Id.Value))
            && request.Educations.All(item => !item.Id.HasValue || educationIds.Contains(item.Id.Value))
            && request.Certifications.All(item => !item.Id.HasValue || certificationIds.Contains(item.Id.Value));
    }

    public static async Task ApplyUpdateAsync(
        IUnitOfWork unitOfWork,
        IModelFactory modelFactory,
        CandidateProfile candidate,
        UpdateCandidateRequestDTO request,
        string actor,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        await SyncCollectionAsync(
            candidate.Skills, request.Skills,
            _ => true, item => item.SkillId, entity => entity.SkillId,
            item => modelFactory.CreateCandidateSkill(
                candidate.Id, item.SkillId, item.ProficiencyLevel, item.YearsOfExperience, actor, ipAddress),
            (item, entity) => entity.Update(item.ProficiencyLevel, item.YearsOfExperience, actor, ipAddress),
            unitOfWork.Repository<CandidateSkill>(), cancellationToken);

        await SyncCollectionAsync(
            candidate.experiences, request.Experiences,
            item => item.Id.HasValue, item => item.Id.GetValueOrDefault(), entity => entity.Id,
            item => modelFactory.CreateCandidateExperience(
                candidate.Id, item.JobTitle, item.CompanyName, item.Location, item.StartDate,
                item.EndDate, item.IsCurrent, item.Description, actor, ipAddress),
            (item, entity) => entity.Update(
                item.JobTitle, item.CompanyName, item.Location, item.StartDate,
                item.EndDate, item.IsCurrent, item.Description, actor, ipAddress),
            unitOfWork.Repository<CandidateExperience>(), cancellationToken);

        await SyncCollectionAsync(
            candidate.educations, request.Educations,
            item => item.Id.HasValue, item => item.Id.GetValueOrDefault(), entity => entity.Id,
            item => modelFactory.CreateCandidateEducation(
                candidate.Id, item.InstitutionName, item.Degree, item.FieldOfStudy, item.StartDate,
                item.EndDate, item.GradeOrGpa, item.Description, actor, ipAddress),
            (item, entity) => entity.Update(
                item.InstitutionName, item.Degree, item.FieldOfStudy, item.StartDate,
                item.EndDate, item.GradeOrGpa, item.Description, actor, ipAddress),
            unitOfWork.Repository<CandidateEducation>(), cancellationToken);

        await SyncCollectionAsync(
            candidate.certifications, request.Certifications,
            item => item.Id.HasValue, item => item.Id.GetValueOrDefault(), entity => entity.Id,
            item => modelFactory.CreateCandidateCertification(
                candidate.Id, item.Name, item.IssuingOrganization, item.IssueDate,
                item.ExpirationDate, item.CredentialId, item.CredentialUrl, actor, ipAddress),
            (item, entity) => entity.Update(
                item.Name, item.IssuingOrganization, item.IssueDate,
                item.ExpirationDate, item.CredentialId, item.CredentialUrl, actor, ipAddress),
            unitOfWork.Repository<CandidateCertification>(), cancellationToken);

        await SyncPreferenceAsync(unitOfWork, modelFactory, candidate, request.Preference, actor, ipAddress, cancellationToken);
    }

    private static async Task SyncCollectionAsync<TRequest, TEntity>(
        ICollection<TEntity> currentItems,
        IReadOnlyCollection<TRequest> requestedItems,
        Func<TRequest, bool> hasExistingId,
        Func<TRequest, Guid> requestId,
        Func<TEntity, Guid> entityId,
        Func<TRequest, TEntity> createEntity,
        Action<TRequest, TEntity> applyUpdate,
        IGenericRepository<TEntity> repository,
        CancellationToken cancellationToken)
        where TEntity : baseClass
    {
        var currentById = currentItems.ToDictionary(entityId);
        var retainedIds = requestedItems.Where(hasExistingId).Select(requestId).ToHashSet();

        foreach (var current in currentItems.Where(item => !retainedIds.Contains(entityId(item))).ToList())
        {
            currentItems.Remove(current);
            await repository.RemoveAsync(current, cancellationToken);
        }

        foreach (var requested in requestedItems)
        {
            var entity = hasExistingId(requested) && currentById.TryGetValue(requestId(requested), out var existing)
                ? existing
                : (TEntity?)null;

            if (entity is null)
            {
                entity = createEntity(requested);
                currentItems.Add(entity);
                await repository.AddAsync(entity, cancellationToken);
                continue;
            }

            applyUpdate(requested, entity);
            await repository.EditAsync(entity, cancellationToken);
        }
    }

    private static async Task SyncPreferenceAsync(
        IUnitOfWork unitOfWork,
        IModelFactory modelFactory,
        CandidateProfile candidate,
        CandidatePreferenceRequestDTO? request,
        string actor,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var repository = unitOfWork.Repository<CandidatePreference>();
        if (request is null)
        {
            if (candidate.Preference is not null)
            {
                await repository.RemoveAsync(candidate.Preference, cancellationToken);
                candidate.SetPreference(null);
            }
            return;
        }

        if (candidate.Preference is null)
        {
            var preference = modelFactory.CreateCandidatePreference(
                candidate.Id,
                request.MinimumMatchScore,
                request.PreferredLocation,
                request.RemoteOnly,
                request.MinimumYearsOfExperience,
                request.MaximumYearsOfExperience,
                request.NotificationEnabled,
                actor,
                ipAddress);

            candidate.SetPreference(preference);
            await repository.AddAsync(preference, cancellationToken);
            return;
        }

        candidate.Preference.Update(
            request.MinimumMatchScore,
            request.PreferredLocation,
            request.RemoteOnly,
            request.MinimumYearsOfExperience,
            request.MaximumYearsOfExperience,
            request.NotificationEnabled,
            actor,
            ipAddress);

        await repository.EditAsync(candidate.Preference, cancellationToken);
    }
}
