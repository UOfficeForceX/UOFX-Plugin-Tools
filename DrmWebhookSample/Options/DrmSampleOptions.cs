namespace drm_webhook_sample.Options;

public sealed class DrmSampleOptions
{
    public const string SectionName = "DrmSample";

    public string StorageRoot { get; set; } = "SampleStorage";

    public string UofxBaseUrl { get; set; } = string.Empty;

    public string AccessToken { get; set; } = string.Empty;

    public bool SkipCallbackWhenNotConfigured { get; set; } = true;
}