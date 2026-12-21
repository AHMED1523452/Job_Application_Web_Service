using JobApplication.Application.Patterns;
using MediatR;

namespace JobApplication.Application.Features.Notifications;

public sealed record DeleteNotificationCommand(long NotificationId) : IRequest<GenericResult<long>>;
