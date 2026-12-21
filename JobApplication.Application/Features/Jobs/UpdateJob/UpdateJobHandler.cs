using AutoMapper;
using FluentValidation;
using JobApplication.Application.Features.Jobs;
using JobApplication.Application.Features.Jobs.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Domain.Factories;
using JobApplication.Domain.Entities;
using JobApplication.Domain.Enums;
using MediatR;
using JobEntity = JobApplication.Domain.Entities.Jobs;

namespace JobApplication.Application.Features.Jobs;

public sealed class UpdateJobHandler : IRequestHandler<UpdateJobCommand, GenericResult<JobDetailsResponseDTO>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _user;
    private readonly IMapper _mapper;
    private readonly IModelFactory _modelFactory;
    private readonly IBackgroundJobService _backgroundJobs;
    private readonly IApplicationCache _cache;

    public UpdateJobHandler(IUnitOfWork uow, ICurrentUserService user, IMapper mapper, IModelFactory modelFactory, IBackgroundJobService backgroundJobs, IApplicationCache cache)
    {
        _uow = uow;
        _user = user;
        _mapper = mapper;
        _modelFactory = modelFactory;
        _backgroundJobs = backgroundJobs;
        _cache = cache;
    }

    public async Task<GenericResult<JobDetailsResponseDTO>> Handle(UpdateJobCommand request, CancellationToken ct)
    {
        var userId = _user.GetCurrentUserIdOrNull();
        if (!userId.HasValue)
            return await Result.FailureAsync<JobDetailsResponseDTO>("Authentication is required.");

        var job = await _uow.Repository<JobEntity>()
            .GetByIdAsyncWithTracking(x => x.Id == request.Id && !x.IsDeleted && !x.IsArchived, ct,
            x => x.HrProfile, x => x.JobCategory, x => x.JobRequirements);

        if (job is null)
            return await Result.FailureAsync<JobDetailsResponseDTO>("Job not found.");
        if (job.HrProfile.UserId != userId)
            return await Result.FailureAsync<JobDetailsResponseDTO>("You can only update your own jobs.");

        var category = await _uow.Repository<JobCategory>().GetByIdAsync(x => x.Id == request.Request.JobCategoryId && !x.IsDeleted && !x.IsArchived, ct);
        if (category is null)
            return await Result.FailureAsync<JobDetailsResponseDTO>("The selected job category was not found.");

        var actor = userId.Value.ToString();
        var ipAddress = _user.UserIP();

        job.UpdateDetails(
            category,
            request.Request.Title.Trim(),
            request.Request.Description?.Trim(),
            request.Request.Address?.Trim(),
            request.Request.Location.Trim(),
            request.Request.Latitude,
            request.Request.Longitude,
            JobHandlerHelpers.MakePoint(request.Request.Latitude, request.Request.Longitude),
            request.Request.ApplicationDeadlineUtc,
            request.Request.EmploymentType,
            actor,
            ipAddress);

        foreach (var old in job.JobRequirements.ToList())
            await _uow.Repository<JobRequirements>().RemoveAsync(old, ct);

        job.ClearRequirements();

        var requirements = await JobHandlerHelpers.MapRequirementsAsync(
            _uow, _modelFactory, job.Id, request.Request.Requirements, actor, ipAddress, ct);

        foreach (var requirement in requirements)
            job.AddRequirement(requirement);

        await _uow.Repository<JobEntity>().EditAsync(job, ct);
        await _uow.SaveChangesAsync(ct);
        await _cache.InvalidateAsync("job:", ct);
        await _cache.InvalidateAsync("job-application:", ct);
        if (job.jobStatus == JobStatus.Published && job.ApplicationDeadlineUtc.HasValue)
        {
            var delay = job.ApplicationDeadlineUtc.Value - DateTime.UtcNow;
            await _backgroundJobs.Schedule<IJobDeadlineService>(service => service.CloseIfExpiredAsync(job.Id, ct), delay > TimeSpan.Zero ? delay : TimeSpan.Zero);
        }
        return await Result.SuccessAsync(await JobHandlerHelpers.ToDetailsAsync(_uow, _mapper, job, userId, ct), "Job updated successfully.");
    }
}

public class UpdateJobCommandValidator : AbstractValidator<UpdateJobCommand>
{
    public UpdateJobCommandValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Request).NotNull();
    }
}
