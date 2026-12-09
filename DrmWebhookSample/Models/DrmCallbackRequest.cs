namespace drm_webhook_sample.Models;

public sealed class DrmCallbackRequest
{
    public string CorrelationId { get; set; } = string.Empty;
}