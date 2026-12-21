using JobApplication.Application.Features.Auth.DTOs;
using JobApplication.Application.Patterns;
using MediatR;

namespace JobApplication.Application.Features.Auth
{
    public sealed record ForgotPasswordCommand(ForgotPasswordRequestDTO Request) : IRequest<GenericResult<string>>;
}
