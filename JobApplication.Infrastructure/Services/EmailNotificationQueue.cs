using Hangfire;
using JobApplication.Application.Interfaces;
using JobApplication.Domain.Entities;
using JobApplication.Domain.Factories;
using Microsoft.Extensions.Logging;

namespace JobApplication.Infrastructure.Services;

public sealed class EmailNotificationQueue : IEmailNotificationQueue
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBackgroundJobService _backgroundJobs;
    private readonly IModelFactory _modelFactory;
    private readonly ILogger<EmailNotificationQueue> _logger;

    public EmailNotificationQueue(
                                    IUnitOfWork unitOfWork,
                                    IBackgroundJobService backgroundJobs,
                                    IModelFactory modelFactory,
                                    ILogger<EmailNotificationQueue> logger)
    {
        _unitOfWork = unitOfWork;
        _backgroundJobs = backgroundJobs;
        _modelFactory = modelFactory;
        _logger = logger;   
    }

    public async Task QueueAsync(
        Guid userId,
        string recipientEmail,
        string subject,
        string htmlBody,
        long? notificationId = null,
        CancellationToken cancellationToken = default)
    {
        var brandedSubject = subject.StartsWith("HireSense", StringComparison.OrdinalIgnoreCase)
            ? subject
            : $"HireSense | {subject}";

        var record = _modelFactory.CreateEmailNotification(
            userId,
            notificationId,
            recipientEmail,
            brandedSubject,
            htmlBody);

        var repository = _unitOfWork.Repository<EmailNotification>();
        await repository.AddAsync(record, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            //. don't mess this line (review this content) 
            await _backgroundJobs.Enqueue<EmailNotificationDeliveryJob>(
                job => job.DeliverAsync(record.Id, CancellationToken.None)); //. AS Enqueue in hangfire
        }
        catch (Exception exception)
        {
            record.MarkAsFailed($"Email could not be queued: {exception.Message}", DateTime.UtcNow);

            await repository.EditAsync(record, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogError(exception, "Unable to queue email notification {EmailNotificationId}.", record.Id);
        }
    }
}
