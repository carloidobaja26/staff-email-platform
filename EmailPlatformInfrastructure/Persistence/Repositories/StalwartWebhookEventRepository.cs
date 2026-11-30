using EmailPlatform.Application.Interfaces;
using EmailPlatform.Domain.Entities;
using EmailPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EmailPlatform.Infrastructure.Persistence.Repositories;

public class StalwartWebhookEventRepository
    : IStalwartWebhookEventRepository
{
    private readonly EmailPlatformDbContext _context;

    public StalwartWebhookEventRepository(
        EmailPlatformDbContext context)
    {
        _context = context;
    }

    public async Task AddSubmissionAsync(
        Guid emailJobId,
        string queueId,
        CancellationToken cancellationToken = default)
    {
        var entity = new StalwartWebhookEvent
        {
            Id = Guid.NewGuid(),
            EventType = "smtp.submitted",
            QueueId = queueId,
            EmailJobId = emailJobId,
            IsProcessed = true,
            ProcessedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _context.StalwartWebhookEvents.AddAsync(
            entity, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<StalwartWebhookEvent?> GetByQueueIdAsync(
        string queueId,
        CancellationToken cancellationToken = default)
    {
        return _context.StalwartWebhookEvents
            .FirstOrDefaultAsync(
                x => x.QueueId == queueId
                     && x.EventType == "smtp.submitted",
                cancellationToken);
    }

    public async Task AddWebhookEventAsync(
        StalwartWebhookEvent webhookEvent,
        CancellationToken cancellationToken = default)
    {
        await _context.StalwartWebhookEvents.AddAsync(
            webhookEvent, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }



    public async Task SaveWebhookEventAsync(
        StalwartWebhookEvent webhookEvent,
        CancellationToken cancellationToken = default)
    {
        // Prevent duplicate webhook events.
        var existingEvent = await _context.StalwartWebhookEvents
            .FirstOrDefaultAsync(
                x => x.EventId == webhookEvent.EventId &&
                     x.EventId != null,
                cancellationToken);

        if (existingEvent != null)
            return;

        // Find the original SMTP submission record.
        var submission = await _context.StalwartWebhookEvents
            .FirstOrDefaultAsync(
                x => x.QueueId == webhookEvent.QueueId &&
                     x.EventType == "smtp.submitted" &&
                     x.EmailJobId != null,
                cancellationToken);

        if (submission == null)
        {
            throw new InvalidOperationException(
                $"No EmailJob submission record found for Stalwart QueueId {webhookEvent.QueueId}.");
        }

        if (submission.EventId == null)
        {
            // Update the original submission record.
            submission.EventId = webhookEvent.EventId;
            submission.EventType = webhookEvent.EventType;
            submission.Payload = webhookEvent.Payload;
            submission.ReceivedAt = webhookEvent.ReceivedAt;
            submission.IsProcessed = true;
            submission.ProcessedAt = DateTime.UtcNow;
        }
        else
        {
            // Create another event for the same EmailJob.
            webhookEvent.EmailJobId = submission.EmailJobId;

            _context.StalwartWebhookEvents.Add(webhookEvent);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

}