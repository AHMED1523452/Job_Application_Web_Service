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

using HrProfileEntity = JobApplication.Domain.Entities.HrProfile;
using JobEntity = JobApplication.Domain.Entities.Jobs;
namespace JobApplication.Application.Features.Jobs;

public sealed class CreateJobHandler : IRequestHandler<CreateJobCommand, GenericResult<JobDetailsResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;
    private readonly IModelFactory _modelFactory;
    private readonly IBackgroundJobService _backgroundJobs;
    private readonly IApplicationCache _cache;

    public CreateJobHandler(IUnitOfWork unitOfWork,
                            ICurrentUserService currentUser,
                            IMapper mapper,
                            IModelFactory modelFactory,
                            IBackgroundJobService backgroundJobs,
                            IApplicationCache cache)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mapper = mapper;
        _modelFactory = modelFactory;
        _backgroundJobs = backgroundJobs;
        _cache = cache;
    }

    public async Task<GenericResult<JobDetailsResponseDTO>> Handle(CreateJobCommand command, CancellationToken ct)
    {
        var userId = _currentUser.GetCurrentUserIdOrNull();
        if (!userId.HasValue)
            return await Result.FailureAsync<JobDetailsResponseDTO>("Authentication is required.");

        var recruiter = await _unitOfWork.Repository<HrProfileEntity>().GetByIdAsync(x => x.UserId == userId.Value, ct);
        if (recruiter is null) return await Result.FailureAsync<JobDetailsResponseDTO>("Create a recruiter profile before posting a job.");

        var category = await _unitOfWork.Repository<JobCategory>().GetByIdAsync(
            x => x.Id == command.Request.JobCategoryId && !x.IsDeleted && !x.IsArchived, ct);
        if (category is null) return await Result.FailureAsync<JobDetailsResponseDTO>("The selected job category was not found.");

        var actor = userId.Value.ToString();
        var ipAddress = _currentUser.UserIP();

        var job = _modelFactory.CreateJob(
            recruiter,
            category,
            command.Request.Title.Trim(),
            command.Request.Description?.Trim(),
            command.Request.Address?.Trim(),
            command.Request.Location.Trim(),
            command.Request.Latitude,
            command.Request.Longitude,
            JobHandlerHelpers.MakePoint(command.Request.Latitude, command.Request.Longitude),
            command.Request.ApplicationDeadlineUtc,
            command.Request.EmploymentType,
            command.Request.InitialStatus,
            actor,
            ipAddress);

        var requirements = await JobHandlerHelpers.MapRequirementsAsync(
            _unitOfWork, _modelFactory, job.Id, command.Request.Requirements, actor, ipAddress, ct);

        foreach (var requirement in requirements)
            job.AddRequirement(requirement);

        await _unitOfWork.Repository<JobEntity>().AddAsync(job, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cache.InvalidateAsync("job:", ct);
        await ScheduleDeadlineCloseAsync(job, ct);
        return await Result.SuccessAsync(await JobHandlerHelpers.ToDetailsAsync(_unitOfWork, _mapper, job, userId, ct), "Job created successfully.");
    }

    private Task ScheduleDeadlineCloseAsync(JobEntity job, CancellationToken ct)
    {
        if (job.jobStatus != JobStatus.Published || !job.ApplicationDeadlineUtc.HasValue) return Task.CompletedTask;
        var delay = job.ApplicationDeadlineUtc.Value - DateTime.UtcNow;
        return _backgroundJobs.Schedule<IJobDeadlineService>(service => service.CloseIfExpiredAsync(job.Id, ct), delay > TimeSpan.Zero ? delay : TimeSpan.Zero);
    }
}

public class CreateJobCommandValidator : AbstractValidator<CreateJobCommand>
{
    public CreateJobCommandValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(x => x.Request).NotNull();
    }
}
