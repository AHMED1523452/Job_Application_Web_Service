using MediatR;
using JobApplication.Application.Patterns;
using JobApplication.Application.Features.Users.DTOs;

namespace JobApplication.Application.Features.Users
{
    public record GetUsersQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null
    ) : IRequest<GenericResult<PaginatedResult<UserResponseDTO>>>;
}
