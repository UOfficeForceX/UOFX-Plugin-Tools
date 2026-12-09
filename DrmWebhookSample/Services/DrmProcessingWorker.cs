namespace drm_webhook_sample.Services;

public sealed class DrmProcessingWorker : BackgroundService
{
    private readonly DrmWebhookQueue _queue;
    private readonly DrmProcessingService _processingService;
    private readonly ILogger<DrmProcessingWorker> _logger;

    public DrmProcessingWorker(
        DrmWebhookQueue queue,
        DrmProcessingService processingService,
        ILogger<DrmProcessingWorker> logger)
    {
        _queue = queue;
        _processingService = processingService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 於背景逐筆處理 Webhook 工作，對應文件中的實作流程。
        await foreach (var notification in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await _processingService.ProcessAsync(notification, stoppingToken);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to process DRM webhook. CorrelationId: {CorrelationId}",
                    notification.Data.CorrelationId);
            }
        }
    }
}