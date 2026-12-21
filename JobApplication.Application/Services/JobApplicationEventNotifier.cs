using System.Net;
using JobApplication.Application.Interfaces;
using JobApplication.Domain.Entities;
using JobApplication.Domain.Enums;
using JobApplication.Domain.Factories;

namespace JobApplication.Application.Services;

/// <summary>Creates the in-app event notification and queues its matching email.</summary>
public static class JobApplicationEventNotifier
{
    public static async Task NotifyAsync(
                                          IUnitOfWork unitOfWork,
                                          IIdentityService identityService,
                                          IEmailNotificationQueue emailQueue,
                                          Guid recipientUserId,
                                          Guid actorUserId,
                                          NotificationType type,
                                          string title,
                                          string message,
                                          string emailSubject,
                                          CancellationToken cancellationToken)
    {
        var notification = new ModelFactory().CreateNotification(
            recipientUserId,
            type,
            title,
            message,
            actorUserId.ToString());

        var repository = unitOfWork.Repository<Notification>();
        await repository.AddAsync(notification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var recipient = await identityService.GetUserContactAsync(recipientUserId, cancellationToken);
        if (recipient is null)
            return;

        await emailQueue.QueueAsync(
            recipient.UserId,
            recipient.Email,
            emailSubject,
            $"<p>{WebUtility.HtmlEncode(message)}</p>",
            notification.Id,
            cancellationToken);
    }
}
