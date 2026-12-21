using AutoMapper;
using FluentValidation;
using JobApplication.Application.Features.Candidate;
using JobApplication.Application.Features.Candidate.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Domain.Factories;
using JobApplication.Domain.Entities;
using MediatR;

namespace JobApplication.Application.Features.Candidate;

public sealed class UpdateCandidateHandler : IRequestHandler<UpdateCandidateCommand, GenericResult<CandidateResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;
    private readonly IModelFactory _modelFactory;
    private readonly IApplicationCache _cache;

    public UpdateCandidateHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IMapper mapper,
        IModelFactory modelFactory,
        IApplicationCache cache)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mapper = mapper;
        _modelFactory = modelFactory;
        _cache = cache;
    }

    public async Task<GenericResult<CandidateResponseDTO>> Handle(UpdateCandidateCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetCurrentUserIdOrNull();
        if (!userId.HasValue)
            return await Result.FailureAsync<CandidateResponseDTO>("Authentication is required.");

        var repository = _unitOfWork.Repository<Domain.Entities.CandidateProfile>();
        var candidate = await repository.GetByIdAsyncWithTracking(
            item => item.Id == command.Id && !item.IsDeleted && !item.IsArchived,
            cancellationToken,
            item => item.Skills,
            item => item.experiences,
            item => item.educations,
            item => item.certifications,
            item => item.Preference);

        if (candidate is null)
            return await Result.FailureAsync<CandidateResponseDTO>("Candidate profile not found.");

        if (candidate.UserId != userId.Value)
            return await Result.FailureAsync<CandidateResponseDTO>("You can only update your own candidate profile.");

        if (!CandidateProfileCollectionUpdater.RequestReferencesOwnedChildren(candidate, command.Request))
            return await Result.FailureAsync<CandidateResponseDTO>("A supplied experience, education, or certification ID does not belong to this profile.");

        var actor = userId.Value.ToString();
        var ipAddress = _currentUser.UserIP();

        candidate.UpdateDetails(
            command.Request.Title,
            command.Request.Description,
            command.Request.YearsOfExperience,
            command.Request.Location,
            actor,
            ipAddress);

        await CandidateProfileCollectionUpdater.ApplyUpdateAsync(
            _unitOfWork, _modelFactory, candidate, command.Request, actor, ipAddress, cancellationToken);

        await repository.EditAsync(candidate, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cache.InvalidateAsync("candidate:", cancellationToken);
        await _cache.InvalidateAsync("job-application:", cancellationToken);

        return await Result.SuccessAsync(
            await CandidateResponseBuilder.BuildAsync(candidate, _unitOfWork, _mapper, cancellationToken),
            "Candidate profile updated successfully.");
    }
}
