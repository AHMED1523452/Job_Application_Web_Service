using JobApplication.Application.Features.JobApplication.DTOs;
using JobApplication.Application.Patterns;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobApplication.Application.Features.JobApplication
{
    public sealed record CloseJobApplicationCommand(Guid appId) : IRequest<GenericResult<CloseJobApplicationResponseDTO>>; 
}
