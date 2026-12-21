using JobApplication.Application.Features.JobApplication.DTOs;
using JobApplication.Application.Patterns;
using MediatR;

namespace JobApplication.Application.Features.JobApplication;

public sealed record GetJobApplicationsQuery(
    Guid JobId,
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    string? OrderBy = null,
    bool OrderDesc = true)
    : IRequest<GenericResult<PaginatedResult<JobApplicationResponseDTO>>>;
