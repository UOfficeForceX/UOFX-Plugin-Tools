using System.Threading.Channels;
using drm_webhook_sample.Models;

namespace drm_webhook_sample.Services;

public sealed class DrmWebhookQueue
{
    // 這個範例使用記憶體佇列即可，能讓請求流程維持簡單。
    private readonly Channel<DrmWebhookNotification> _channel =
        Channel.CreateUnbounded<DrmWebhookNotification>();

    public ValueTask EnqueueAsync(DrmWebhookNotification notification, CancellationToken cancellationToken) =>
        _channel.Writer.WriteAsync(notification, cancellationToken);

    public IAsyncEnumerable<DrmWebhookNotification> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}