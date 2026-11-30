
using System.Globalization;
using System.Text.Json;
using EmailPlatform.Application.Interfaces;
using EmailPlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EmailPlatform.Application.Services;

public class StalwartWebhookService : IStalwartWebhookService
{
    private readonly IStalwartWebhookEventRepository _repository;
    private readonly ILogger<StalwartWebhookService> _logger;

    public StalwartWebhookService(
        IStalwartWebhookEventRepository repository,
        ILogger<StalwartWebhookService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task ProcessAsync(
        JsonElement payload,
        CancellationToken cancellationToken = default)
    {
        if (!payload.TryGetProperty("events", out var events) ||
            events.ValueKind != JsonValueKind.Array)
        {
            _logger.LogWarning(
                "Stalwart webhook payload does not contain a valid events array.");

            return;
        }

        foreach (var webhookEvent in events.EnumerateArray())
        {
            try
            {
                await ProcessEventAsync(
                    webhookEvent,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process a Stalwart webhook event.");
            }
        }
    }

    private async Task ProcessEventAsync(
        JsonElement webhookEvent,
        CancellationToken cancellationToken)
    {
        var eventId = GetString(webhookEvent, "id");
        var eventType = GetString(webhookEvent, "type");
        var createdAtString = GetString(webhookEvent, "createdAt");

        if (!webhookEvent.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Object)
        {
            _logger.LogWarning(
                "Stalwart webhook event {EventId} has no valid data object.",
                eventId);

            return;
        }

        var queueId = GetRawValue(data, "queueId");

        if (string.IsNullOrWhiteSpace(queueId))
        {
            _logger.LogWarning(
                "Stalwart webhook event {EventId} has no queueId. EventType={EventType}",
                eventId,
                eventType);

            return;
        }

        DateTime? eventCreatedAt = null;

        if (DateTimeOffset.TryParse(
            createdAtString,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal,
            out var parsedDate))
        {
            eventCreatedAt = parsedDate.UtcDateTime;
        }

        var entity = new StalwartWebhookEvent
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            EventType = eventType ?? "unknown",
            QueueId = queueId,
            Payload = webhookEvent.GetRawText(),
            IsProcessed = true,
            ProcessedAt = DateTime.UtcNow,
            CreatedAt = eventCreatedAt ?? DateTime.UtcNow,
            ReceivedAt = DateTime.UtcNow
        };

        await _repository.SaveWebhookEventAsync(
            entity,
            cancellationToken);

        _logger.LogInformation(
            "Processed Stalwart webhook. EventId={EventId}, EventType={EventType}, QueueId={QueueId}",
            eventId,
            eventType,
            queueId);
    }

    private static string? GetString(
        JsonElement element,
        string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
            return null;

        return property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : property.ToString();
    }

    private static string? GetRawValue(
        JsonElement element,
        string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
            return null;

        return property.ValueKind switch
        {
            JsonValueKind.String => property.GetString(),
            JsonValueKind.Number => property.GetRawText(),
            _ => null
        };
    }
}
