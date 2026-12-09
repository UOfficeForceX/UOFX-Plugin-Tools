namespace drm_webhook_sample.Models;

public sealed class DrmWebhookNotification
{
    public string Id { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public DateTimeOffset Timestamp { get; set; }

    public string Version { get; set; } = string.Empty;

    public DrmNotificationSource Source { get; set; } = new();

    public DrmNotificationData Data { get; set; } = new();
}

public sealed class DrmNotificationSource
{
    public string CorpId { get; set; } = string.Empty;

    public string ChannelType { get; set; } = string.Empty;

    public string ChannelId { get; set; } = string.Empty;
}

public sealed class DrmNotificationData
{
    public string CorpId { get; set; } = string.Empty;

    public string CorrelationId { get; set; } = string.Empty;

    public List<DrmNotificationFile> Files { get; set; } = [];
}

public sealed class DrmNotificationFile
{
    public string Id { get; set; } = string.Empty;

    public string OriginalFilePath { get; set; } = string.Empty;

    public string DecryptedFilePath { get; set; } = string.Empty;
}