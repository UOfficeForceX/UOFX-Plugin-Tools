using drm_webhook_sample.Options;
using drm_webhook_sample.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// 綁定範例專案所需設定，供檔案處理與 Callback 呼叫使用。
builder.Services.Configure<DrmSampleOptions>(
builder.Configuration.GetSection(DrmSampleOptions.SectionName));
// 將 Webhook 請求先放入佇列，讓 API 可以立即回應 200。
builder.Services.AddSingleton<DrmWebhookQueue>();
builder.Services.AddHttpClient<DrmCallbackClient>();
builder.Services.AddSingleton<DrmProcessingService>();
// 由背景工作程序取出佇列中的工作並非同步處理。
builder.Services.AddHostedService<DrmProcessingWorker>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
