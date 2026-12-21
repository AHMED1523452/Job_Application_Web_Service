using JobApplication.Application.Features.Candidate.DTOs;
using JobApplication.Application.Patterns;
using MediatR;
using System;

namespace JobApplication.Application.Features.Candidate
{
    public sealed record UpdateCandidateCommand(Guid Id, UpdateCandidateRequestDTO Request) : IRequest<GenericResult<CandidateResponseDTO>>;
}
