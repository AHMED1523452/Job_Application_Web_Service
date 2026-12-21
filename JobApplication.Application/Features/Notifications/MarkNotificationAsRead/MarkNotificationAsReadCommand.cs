using JobApplication.Application.Patterns;
using MediatR;

namespace JobApplication.Application.Features.Notifications;

public sealed record MarkNotificationAsReadCommand(long NotificationId) : IRequest<GenericResult<long>>;
