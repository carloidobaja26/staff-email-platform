
namespace EmailPlatform.Domain.Entities;

public class StalwartWebhookEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string? EventId { get; set; }

    public string EventType { get; set; } = null!;

    public string QueueId { get; set; } = null!;

    // Foreign key
    public Guid EmailJobId { get; set; }

    // Navigation property
    public EmailJob EmailJob { get; set; } = null!;

    public string? Payload { get; set; }

    public bool IsProcessed { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public string? ProcessingError { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReceivedAt { get; set; }
}
