using ATS_Checker_Job_Application_Web_Service.Extensions;
using Asp.Versioning;
using JobApplication.Application.Features.Messages;
using JobApplication.Application.Features.Messages.DTOs;
using JobApplication.Application.Patterns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ATS_Checker_Job_Application_Web_Service.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/chats/{chatId:guid}/messages")]
[Authorize(Roles = "User,Recruiter")]
public sealed class MessagesController : ControllerBase
{
    private readonly IMediator _mediator;
    public MessagesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(GenericResult<PaginatedResult<MessageResponseDTO>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetChatMessages(
        Guid chatId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30,
        CancellationToken cancellationToken = default) =>
        (await _mediator.Send(new GetChatMessagesQuery(chatId, page, pageSize), cancellationToken)).ToActionResult(this);

    [HttpPost]
    [ProducesResponseType(typeof(GenericResult<MessageResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SendMessage(
        Guid chatId,
        [FromBody] SendMessageRequestDTO request,
        CancellationToken cancellationToken) =>
        (await _mediator.Send(new SendMessageCommand(chatId, request), cancellationToken)).ToActionResult(this);

    [HttpPatch("read")]
    [ProducesResponseType(typeof(GenericResult<int>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkMessagesRead(Guid chatId, CancellationToken cancellationToken) =>
        (await _mediator.Send(new MarkMessagesReadCommand(chatId), cancellationToken)).ToActionResult(this);
}
