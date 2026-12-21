using ATS_Checker_Job_Application_Web_Service.Extensions;
using ATS_Checker_Job_Application_Web_Service.RateLimiting;
using Asp.Versioning;
using JobApplication.Application.Common.Errors;
using JobApplication.Application.Features.Auth;
using JobApplication.Application.Features.Auth.DTOs;
using JobApplication.Application.Patterns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ATS_Checker_Job_Application_Web_Service.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        [HttpPost("register/candidate")]
        [ProducesResponseType(typeof(GenericResult<RegisterResponseDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<GenericResult<RegisterResponseDTO>>> Register(
            [FromBody] RegisterRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RegisterCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("register/recruiter")]
        [ProducesResponseType(typeof(GenericResult<RegisterResponseDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<GenericResult<RegisterResponseDTO>>> RegisterRecruiter(
            [FromBody] RecruiterRegisterRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RegisterRecruiterCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        //. Admin must registered for another admin 
        [Authorize(Roles = "Admin")]
        [HttpPost("register/admin")]
        [ProducesResponseType(typeof(GenericResult<RegisterResponseDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<GenericResult<RegisterResponseDTO>>> RegisterAdmin(
            [FromBody] RegisterRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RegisterAdminCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(GenericResult<LoginResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<GenericResult<LoginResponseDTO>>> Login(
            [FromBody] LoginRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new LoginCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("verify-email")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GenericResult<string>>> VerifyEmail(
            [FromBody] VerifyEmailRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new VerifyEmailCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(GenericResult<LoginResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GenericResult<LoginResponseDTO>>> Refresh(
            [FromBody] RefreshTokenRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RefreshTokenCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GenericResult<string>>> ForgotPassword(
            [FromBody] ForgotPasswordRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ForgotPasswordCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GenericResult<string>>> ResetPassword(
            [FromBody] ResetPasswordRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ResetPasswordCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GenericResult<string>>> ChangePassword(
            [FromBody] ChangePasswordRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ChangePasswordCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [HttpPost("logout")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GenericResult<string>>> Logout(
            [FromBody] LogoutRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new LogoutCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("revoke-user")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<GenericResult<string>>> RevokeUser(
            [FromBody] RevokeUserRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RevokeUserCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("unrevoke-user")]
        [ProducesResponseType(typeof(GenericResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<GenericResult<string>>> UnRevokeUser(
            [FromBody] UnRevokeUserRequestDTO request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UnRevokeUserCommand(request), cancellationToken);
            return result.ToActionResult(this);
        }
    }
}
