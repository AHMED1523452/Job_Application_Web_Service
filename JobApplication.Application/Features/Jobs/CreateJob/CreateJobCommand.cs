using JobApplication.Application.Features.Jobs.DTOs;
using JobApplication.Application.Patterns;
using MediatR;

namespace JobApplication.Application.Features.Jobs
{
    public sealed record CreateJobCommand(JobRequestDTO Request) : IRequest<GenericResult<JobDetailsResponseDTO>>;
}
