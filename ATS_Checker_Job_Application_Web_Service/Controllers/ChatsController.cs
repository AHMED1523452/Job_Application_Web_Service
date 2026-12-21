using ATS_Checker_Job_Application_Web_Service.Extensions;
using Asp.Versioning;
using JobApplication.Application.Features.Chat;
using JobApplication.Application.Features.Chat.DTOs;
using JobApplication.Application.Patterns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ATS_Checker_Job_Application_Web_Service.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/chats")]
[Authorize(Roles = "User,Recruiter")]
public sealed class ChatsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ChatsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [ProducesResponseType(typeof(GenericResult<CreateChatResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreateChatRequestDTO request, CancellationToken ct) =>
        (await _mediator.Send(new CreateChatCommand(request), ct)).ToActionResult(this);

    [HttpGet("mine")]
    [ProducesResponseType(typeof(GenericResult<PaginatedResult<ChatResponseDTO>>), StatusCodes.Status200OK)]

    public async Task<IActionResult> GetMine([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        (await _mediator.Send(new GetMyChatsQuery(page, pageSize), ct)).ToActionResult(this);

    [HttpGet("{chatId:guid}")]
    [ProducesResponseType(typeof(GenericResult<ChatResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid chatId, CancellationToken ct) =>
        (await _mediator.Send(new GetChatByIdQuery(chatId), ct)).ToActionResult(this);
}
