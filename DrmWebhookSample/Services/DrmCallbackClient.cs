using System.Net.Http.Headers;
using System.Net.Http.Json;
using drm_webhook_sample.Models;
using drm_webhook_sample.Options;
using Microsoft.Extensions.Options;

namespace drm_webhook_sample.Services;

public sealed class DrmCallbackClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DrmCallbackClient> _logger;
    private readonly DrmSampleOptions _options;

    public DrmCallbackClient(
        HttpClient httpClient,
        IOptions<DrmSampleOptions> options,
        ILogger<DrmCallbackClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _options = options.Value;
    }

    public async Task SendCompletionAsync(string correlationId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.UofxBaseUrl) || string.IsNullOrWhiteSpace(_options.AccessToken))
        {
            if (_options.SkipCallbackWhenNotConfigured)
            {
                _logger.LogWarning(
                    "Callback skipped because UofxBaseUrl or AccessToken is not configured. CorrelationId: {CorrelationId}",
                    correlationId);
                return;
            }

            throw new InvalidOperationException("Callback configuration is incomplete.");
        }

        var baseUri = new Uri(AppendTrailingSlash(_options.UofxBaseUrl));
        var requestUri = new Uri(baseUri, "webhook/api/v1.0/drm/filecallback");

        // 依照 DRM 文件中的格式組成 Callback 請求內容。
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = JsonContent.Create(new DrmCallbackRequest
            {
                CorrelationId = correlationId,
            })
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _options.AccessToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Callback failed with status {(int)response.StatusCode}: {body}");
        }

        _logger.LogInformation(
            "Callback completed successfully. CorrelationId: {CorrelationId}",
            correlationId);
    }

    private static string AppendTrailingSlash(string value) =>
        value.EndsWith('/') ? value : value + "/";
}