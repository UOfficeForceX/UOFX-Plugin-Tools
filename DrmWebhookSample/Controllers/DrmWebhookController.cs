using drm_webhook_sample.Models;
using drm_webhook_sample.Services;
using Microsoft.AspNetCore.Mvc;

namespace drm_webhook_sample.Controllers;

[ApiController]
[Route("api/drm")]
public sealed class DrmWebhookController : ControllerBase
{
    private readonly DrmWebhookQueue _queue;
    private readonly ILogger<DrmWebhookController> _logger;

    public DrmWebhookController(DrmWebhookQueue queue, ILogger<DrmWebhookController> logger)
    {
        _queue = queue;
        _logger = logger;
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> ReceiveWebhookAsync(
        [FromBody] DrmWebhookNotification notification,
        CancellationToken cancellationToken)
    {
        if (!string.Equals(notification.Type, "drm.files.changed", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Only drm.files.changed notifications are supported by this sample.");
        }

        if (string.IsNullOrWhiteSpace(notification.Data.CorrelationId))
        {
            return BadRequest("correlationId is required.");
        }

        if (notification.Data.Files.Count == 0)
        {
            return BadRequest("At least one file item is required.");
        }

        // 將工作排入佇列後立即回應，避免 Webhook 發送端等待逾時。
        await _queue.EnqueueAsync(notification, cancellationToken);

        _logger.LogInformation(
            "Webhook accepted. CorrelationId: {CorrelationId}, Files: {Count}",
            notification.Data.CorrelationId,
            notification.Data.Files.Count);

        return Ok(new { message = "Webhook received." });
    }
}