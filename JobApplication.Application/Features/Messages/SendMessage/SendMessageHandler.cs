using FluentValidation;
using JobApplication.Application.Features.Messages;
using JobApplication.Application.Features.Messages.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Domain.Entities;
using JobApplication.Domain.Factories;
using MediatR;
using ChatEntity = JobApplication.Domain.Entities.Chat;

namespace JobApplication.Application.Features.Messages;

public sealed class SendMessageHandler : IRequestHandler<SendMessageCommand, GenericResult<MessageResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IModelFactory _modelFactory;

    public SendMessageHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IModelFactory modelFactory)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _modelFactory = modelFactory;
    }

    public async Task<GenericResult<MessageResponseDTO>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetCurrentUserIdOrNull();
        if (!userId.HasValue)
            return await Result.FailureAsync<MessageResponseDTO>("Authentication is required.");

        if (!await _unitOfWork.Repository<ChatParticipant>().AnyAsync(
                participant => participant.ChatId == request.ChatId && participant.UserId == userId.Value,
                cancellationToken))
            return await Result.FailureAsync<MessageResponseDTO>("Chat not found or access denied.");

        if (request.Request.MediaFileId.HasValue && !await _unitOfWork.Repository<MediaFile>().AnyAsync(
                file => file.MediaFileID == request.Request.MediaFileId.Value && !file.IsDeleted && !file.IsArchived,
                cancellationToken))
            return await Result.FailureAsync<MessageResponseDTO>("Attachment was not found or is unavailable.");

        var chat = await _unitOfWork.Repository<ChatEntity>()
            .GetByIdAsyncWithTracking(entity => entity.Id == request.ChatId, cancellationToken);
        if (chat is null)
            return await Result.FailureAsync<MessageResponseDTO>("Chat not found.");

        var message = _modelFactory.CreateMessage(
            request.ChatId,
            userId.Value,
            request.Request.Content?.Trim() ?? string.Empty,
            request.Request.MediaFileId,
            DateTime.UtcNow);

        chat.RegisterMessage(message.SentAt);
        await _unitOfWork.Repository<Message>().AddAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await Result.SuccessAsync(new MessageResponseDTO
        {
            Id = message.Id,
            ChatId = message.ChatId,
            SenderId = message.SenderId,
            Content = message.Content,
            MediaFileId = message.MediaFileId,
            IsRead = message.IsRead,
            SentAt = message.SentAt
        }, "Message sent.");
    }
}

public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(command => command.ChatId).NotEmpty();
        RuleFor(command => command.Request)
            .NotNull()
            .DependentRules(() =>
            {
                RuleFor(command => command.Request.Content).MaximumLength(5000);
                RuleFor(command => command.Request)
                    .Must(request => !string.IsNullOrWhiteSpace(request.Content) || request.MediaFileId.HasValue)
                    .WithMessage("Provide message content, an attachment, or both.");
                RuleFor(command => command.Request.MediaFileId)
                    .Must(id => !id.HasValue || id.Value != Guid.Empty)
                    .WithMessage("MediaFileId must be a valid identifier.");
            });
    }
}
