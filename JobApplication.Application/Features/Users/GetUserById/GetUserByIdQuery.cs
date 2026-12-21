using MediatR;
using JobApplication.Application.Patterns;
using JobApplication.Application.Features.Users.DTOs;

namespace JobApplication.Application.Features.Users
{
    public record GetUserByIdQuery(
        Guid UserId
    ) : IRequest<GenericResult<UserResponseDTO>>;
}
