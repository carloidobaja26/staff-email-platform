
using System.Text.Json;

namespace EmailPlatform.Application.Interfaces;

public interface IStalwartWebhookService
{
    Task ProcessAsync(
        JsonElement payload,
        CancellationToken cancellationToken = default);
}
