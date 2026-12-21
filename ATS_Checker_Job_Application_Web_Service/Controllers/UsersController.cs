using ATS_Checker_Job_Application_Web_Service.Extensions;
using ATS_Checker_Job_Application_Web_Service.RateLimiting;
using Asp.Versioning;
using JobApplication.Application.Features.Users;
using JobApplication.Application.Features.Users.DTOs;
using JobApplication.Application.Patterns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ATS_Checker_Job_Application_Web_Service.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/users")]
    [Authorize]
    [EnableRateLimiting(RateLimitPolicies.Users)]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ApiVersion("2.0")]
        [ApiVersion("1.0")]
        [ProducesResponseType(typeof(GenericResult<PaginatedResult<UserResponseDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<GenericResult<PaginatedResult<UserResponseDTO>>>> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetUsersQuery(page, pageSize, search), cancellationToken);

            return result.ToActionResult(this);
        }

        [HttpGet("{userId:guid}")]
        [ProducesResponseType(typeof(GenericResult<UserResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GenericResult<UserResponseDTO>>> GetUserById(
            Guid userId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(userId), cancellationToken);

            return result.ToActionResult(this);
        }

        [HttpPut("{userId:guid}")]
        [ProducesResponseType(typeof(GenericResult<UserResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GenericResult<UserResponseDTO>>> UpdateUser(
            Guid userId,
            [FromBody] UpdateUserRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateUserCommand(userId, request), cancellationToken);

            return result.ToActionResult(this);
        }

        [HttpDelete("{userId:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(GenericResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GenericResult<bool>>> DeleteUser(
            Guid userId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteUserCommand(userId), cancellationToken);

            return result.ToActionResult(this);
        }
    }
}
