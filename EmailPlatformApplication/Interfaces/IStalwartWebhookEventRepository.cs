using EmailPlatform.Application.Common.Pagination;
using EmailPlatform.Application.Common.Responses;
using EmailPlatform.Domain.Entities;

namespace EmailPlatform.Application.Interfaces;

public interface IStalwartWebhookEventRepository
{
    Task AddSubmissionAsync(
        Guid emailJobId,
        string queueId,
        CancellationToken cancellationToken = default);

    Task<StalwartWebhookEvent?> GetByQueueIdAsync(
        string queueId,
        CancellationToken cancellationToken = default);

    Task AddWebhookEventAsync(
        StalwartWebhookEvent webhookEvent,
        CancellationToken cancellationToken = default);

    Task SaveWebhookEventAsync(
        StalwartWebhookEvent webhookEvent,
        CancellationToken cancellationToken = default);
}