using FluentValidation;
using JobApplication.Application.Features.Users.DTOs;
using JobApplication.Application.Features.Users;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace JobApplication.Application.Features.Users
{
    public class GetUsersHandler : IRequestHandler<GetUsersQuery, GenericResult<PaginatedResult<UserResponseDTO>>>
    {
        private readonly IUserService _userService;

        public GetUsersHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<GenericResult<PaginatedResult<UserResponseDTO>>> Handle(
            GetUsersQuery request, CancellationToken cancellationToken)
        {
            return await _userService.GetAllUsersAsync(
                request.Page, request.PageSize, request.Search, cancellationToken);
        }
    }

    public class GetUsersValidator : AbstractValidator<GetUsersQuery>
    {
        public GetUsersValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }
}
