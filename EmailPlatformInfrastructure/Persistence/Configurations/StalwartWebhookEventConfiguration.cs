
using EmailPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmailPlatform.Infrastructure.Persistence.Configurations;

public class StalwartWebhookEventConfiguration
    : IEntityTypeConfiguration<StalwartWebhookEvent>
{
    public void Configure(
        EntityTypeBuilder<StalwartWebhookEvent> builder)
    {
        builder.ToTable("stalwart_webhook_events");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EventId)
            .HasMaxLength(100);

        builder.Property(x => x.EventType)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.QueueId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.EmailJobId)
            .IsRequired();

        builder.Property(x => x.Payload)
            .HasColumnType("jsonb");

        builder.Property(x => x.ProcessingError)
            .HasMaxLength(2000);

        // EmailJob (1) -> StalwartWebhookEvents (Many)
        builder.HasOne(x => x.EmailJob)
            .WithMany(x => x.StalwartWebhookEvents)
            .HasForeignKey(x => x.EmailJobId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Each actual Stalwart event must be unique.
        builder.HasIndex(x => x.EventId)
            .IsUnique()
            .HasFilter("\"EventId\" IS NOT NULL");

        builder.HasIndex(x => x.QueueId);

        builder.HasIndex(x => x.EmailJobId);

        builder.HasIndex(x => x.IsProcessed);
    }
}
