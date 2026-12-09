using drm_webhook_sample.Models;
using drm_webhook_sample.Options;
using Microsoft.Extensions.Options;

namespace drm_webhook_sample.Services;

public sealed class DrmProcessingService
{
    private readonly DrmCallbackClient _callbackClient;
    private readonly ILogger<DrmProcessingService> _logger;
    private readonly DrmSampleOptions _options;

    public DrmProcessingService(
        DrmCallbackClient callbackClient,
        IOptions<DrmSampleOptions> options,
        ILogger<DrmProcessingService> logger)
    {
        _callbackClient = callbackClient;
        _logger = logger;
        _options = options.Value;
    }

    public async Task ProcessAsync(DrmWebhookNotification notification, CancellationToken cancellationToken)
    {
        foreach (var file in notification.Data.Files)
        {
            await CopyToDecryptedPathAsync(file, cancellationToken);
        }

        // 待通知中的所有檔案都處理完成後，再回呼通知 UOF X。
        await _callbackClient.SendCompletionAsync(notification.Data.CorrelationId, cancellationToken);
    }

    private async Task CopyToDecryptedPathAsync(
        DrmNotificationFile file,
        CancellationToken cancellationToken)
    {
        var originalPath = ResolveStoragePath(file.OriginalFilePath);
        var decryptedPath = ResolveStoragePath(file.DecryptedFilePath);

        if (!File.Exists(originalPath))
        {
            throw new FileNotFoundException(
                $"Original file was not found: {originalPath}",
                originalPath);
        }

        var directory = Path.GetDirectoryName(decryptedPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // 範例以複製檔案模擬 DRM 解密，讓整體流程可以直接執行驗證。
        await using var source = File.OpenRead(originalPath);
        await using var target = File.Create(decryptedPath);
        await source.CopyToAsync(target, cancellationToken);

        _logger.LogInformation(
            "File copied from {OriginalPath} to {DecryptedPath}. In this sample, copy represents DRM decryption.",
            originalPath,
            decryptedPath);
    }

    private string ResolveStoragePath(string relativePath)
    {
        var normalized = relativePath
            .Replace('/', Path.DirectorySeparatorChar)
            .TrimStart(Path.DirectorySeparatorChar);

        var rootPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, _options.StorageRoot));
        var fullPath = Path.GetFullPath(Path.Combine(rootPath, normalized));

        // 避免 Webhook 傳入的相對路徑跳脫範例專案的儲存根目錄。
        if (!fullPath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Path escapes storage root: {relativePath}");
        }

        return fullPath;
    }
}