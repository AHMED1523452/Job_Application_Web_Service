using AutoMapper;
using FluentValidation;
using JobApplication.Application.Features.Candidate;
using JobApplication.Application.Features.Candidate.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Domain.Factories;
using JobApplication.Domain.Entities;
using JobApplication.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace JobApplication.Application.Features.Candidate;

public sealed class CreateCandidateHandler :
    IRequestHandler<CreateCandidateCommand, GenericResult<CandidateResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;
    private readonly IModelFactory _modelFactory;
    private readonly IApplicationCache _cache;
    private readonly IFileStorageService _fileStorage;
    private readonly ILogger<CreateCandidateHandler> _logger;

    public CreateCandidateHandler(IUnitOfWork unitOfWork,
                                  ICurrentUserService currentUser,
                                  IMapper mapper,
                                  IModelFactory modelFactory,
                                  IApplicationCache cache,
                                  IFileStorageService fileStorage,
                                  ILogger<CreateCandidateHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mapper = mapper;
        _modelFactory = modelFactory;
        _cache = cache;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<GenericResult<CandidateResponseDTO>> Handle(CreateCandidateCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetCurrentUserIdOrNull();
        if (!userId.HasValue)
            return await Result.FailureAsync<CandidateResponseDTO>("Authentication is required.");

        var candidates = _unitOfWork.Repository<Domain.Entities.CandidateProfile>();

        if (await candidates.AnyAsync(candidate => candidate.UserId == userId.Value, cancellationToken))
            return await Result.FailureAsync<CandidateResponseDTO>("A candidate profile already exists for this account.");

        var request = command.Request;
        var actor = userId.Value.ToString();
        var ipAddress = _currentUser.UserIP();

        var candidate = _modelFactory.CreateCandidateProfile(
            userId.Value,
            request.Title,
            request.Description,
            request.YearsOfExperience,
            request.Location,
            actor,
            ipAddress);

        foreach (var skill in request.Skills)
            candidate.Skills.Add(_modelFactory.CreateCandidateSkill(
                candidate.Id,
                skill.SkillId,
                skill.ProficiencyLevel,
                skill.YearsOfExperience,
                actor,
                ipAddress));

        foreach (var experience in request.Experiences)
            candidate.experiences.Add(_modelFactory.CreateCandidateExperience(
                candidate.Id,
                experience.JobTitle,
                experience.CompanyName,
                experience.Location,
                experience.StartDate,
                experience.EndDate,
                experience.IsCurrent,
                experience.Description,
                actor,
                ipAddress));

        foreach (var education in request.Educations)
            candidate.educations.Add(_modelFactory.CreateCandidateEducation(
                candidate.Id,
                education.InstitutionName,
                education.Degree,
                education.FieldOfStudy,
                education.StartDate,
                education.EndDate,
                education.GradeOrGpa,
                education.Description,
                actor,
                ipAddress));

        foreach (var certification in request.Certifications)
            candidate.certifications.Add(_modelFactory.CreateCandidateCertification(
                candidate.Id,
                certification.Name,
                certification.IssuingOrganization,
                certification.IssueDate,
                certification.ExpirationDate,
                certification.CredentialId,
                certification.CredentialUrl,
                actor,
                ipAddress));

        if (request.Preference is not null)
            candidate.SetPreference(_modelFactory.CreateCandidatePreference(
                candidate.Id,
                request.Preference.MinimumMatchScore,
                request.Preference.PreferredLocation,
                request.Preference.RemoteOnly,
                request.Preference.MinimumYearsOfExperience,
                request.Preference.MaximumYearsOfExperience,
                request.Preference.NotificationEnabled,
                actor,
                ipAddress));

        string? uploadedImagePath = null;
        if (command.ProfileImage is not null)
        {
            var image = command.ProfileImage;
            var safeFileName = Path.GetFileName(image.FileName);

            uploadedImagePath = await _fileStorage.UploadAsync(
                image.FileStream,
                safeFileName,
                FileCategory.ProfileImage.ToString(),
                image.ContentType,
                "candidate-profile-images",
                cancellationToken);

            var mediaFile = _modelFactory.CreateMediaFile(
                safeFileName,
                uploadedImagePath,
                image.ContentType,
                Path.GetExtension(safeFileName).ToLowerInvariant(),
                image.FileSize,
                null,
                MediaType.ProfileImage,
                actor,
                ipAddress);

            candidate.SetProfileImage(mediaFile);
            await _unitOfWork.Repository<MediaFile>().AddAsync(mediaFile, cancellationToken);
        }

        try
        {
            await candidates.AddAsync(candidate, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            if (uploadedImagePath is not null)
            {
                try
                {
                    await _fileStorage.DeleteAsync(
                        uploadedImagePath, FileCategory.ProfileImage.ToString(), CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    _logger.LogError(cleanupException,
                        "Could not remove uploaded profile image {StoragePath} after candidate creation failed.",
                        uploadedImagePath);
                }
            }

            _logger.LogError(exception, "Could not save candidate profile for user {UserId}.", userId.Value);
            throw;
        }

        await _cache.InvalidateAsync("candidate:", cancellationToken);
        await _cache.InvalidateAsync("job-application:", cancellationToken);

        return await Result.SuccessAsync(
            await CandidateResponseBuilder.BuildAsync(candidate, _unitOfWork, _mapper, cancellationToken),
            "Candidate profile created successfully.");
    }
}
