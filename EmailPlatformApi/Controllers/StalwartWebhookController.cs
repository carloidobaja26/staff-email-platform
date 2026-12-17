
using System.Text.Json;
using EmailPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmailPlatformApi.Controllers;

[ApiController]
[Route("api/webhooks/stalwart")]
public class StalwartWebhookController : ControllerBase
{
    private readonly ILogger<StalwartWebhookController> _logger;

    private readonly IStalwartWebhookService _stalwartWebhookService;


    public StalwartWebhookController(
        IStalwartWebhookService stalwartWebhookService,
        ILogger<StalwartWebhookController> logger)
    {
        _logger = logger;
        _stalwartWebhookService = stalwartWebhookService;
    }

    // [HttpPost]
    // public IActionResult Receive([FromBody] JsonElement payload)
    // {
    //     var json = payload.GetRawText();
    //     _logger.LogInformation(
    //         "Stalwart webhook trigger");
    //     _logger.LogInformation(
    //         "Stalwart webhook received Payload {Payload}",
    //         json);

    //     return Ok(new
    //     {
    //         success = true,
    //         message = "Stalwart webhook received."
    //     });
    // }

    // EmailPlatform --> gateway --> staltwart
    //staltwart --> emailPlatform
    [HttpPost]
    public async Task<IActionResult> Receive(
        [FromBody] JsonElement payload,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stalwart webhook triggered.");

        _logger.LogInformation(
            "Stalwart webhook received Payload: {Payload}",
            payload.GetRawText());

        await _stalwartWebhookService.ProcessAsync(
            payload,
            cancellationToken);

        return Ok(new
        {
            success = true,
            message = "Stalwart webhook processed."
        });
    }
}
