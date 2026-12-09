using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Cronos;
using System.Diagnostics;

namespace UOFXTaskEngine
{

    public class SchedulerService : BackgroundService
    {
        private const string DefaultTimeZoneId = "Taipei Standard Time";
        private readonly TimeZoneInfo? _timeZone;
        private volatile ScheduledJob[] _scheduledJobs;
        private readonly ILogger<SchedulerService> _logger;
        private Timer _timer;

        public SchedulerService(IConfiguration configuration, ILogger<SchedulerService> logger)
        {
            _logger = logger;
            // 服務啟動時決定共用時區；重新載入只更新排程清單。
            _timeZone = LoadTimeZone(configuration);
            _scheduledJobs = LoadScheduledJobs(configuration);

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "\\Logs", $"{DateTime.Now.ToString("yyyyMMdd")}-Error.txt");
            //確認資料夾存在
            if (!Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "\\Logs")))
            {
                Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "\\Logs"));
            }

            //監聽 appsetting 內容改變
            ChangeToken.OnChange(
                () => configuration.GetReloadToken(),
                () => ChangeAppSettingContentEvent(configuration));
        }

        private void ChangeAppSettingContentEvent(IConfiguration configuration)
        {
            // 沿用主機已重新載入的設定，只更新排程清單。
            _scheduledJobs = LoadScheduledJobs(configuration);
            Console.WriteLine("AppSettings changed");
        }

        private static ScheduledJob[] LoadScheduledJobs(IConfiguration configuration)
        {
            return configuration.GetSection("ScheduledJobs").Get<ScheduledJob[]>() ?? Array.Empty<ScheduledJob>();
        }

        // 服務只讀取根層時區；未填或無效時共用預設的臺灣時區。
        private TimeZoneInfo? LoadTimeZone(IConfiguration configuration)
        {
            var timeZoneId = configuration["TimeZoneId"]?.Trim();
            if (!string.IsNullOrEmpty(timeZoneId) && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone))
            {
                return timeZone;
            }

            if (!TimeZoneInfo.TryFindSystemTimeZoneById(DefaultTimeZoneId, out var defaultTimeZone))
            {
                _logger.LogError("Scheduling is disabled: default time zone {DefaultTimeZoneId} is unavailable.", DefaultTimeZoneId);
                return null;
            }

            if (!string.IsNullOrEmpty(timeZoneId))
            {
                _logger.LogWarning("Invalid scheduler time zone {TimeZoneId}; using {DefaultTimeZoneId}.", timeZoneId, DefaultTimeZoneId);
            }

            return defaultTimeZone;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {

                await ExecuteScheduledTasksAsync();

                // 每10sec檢查一次
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }

        private async Task ExecuteScheduledTasksAsync()
        {
            if (_timeZone != null)
            {
                foreach (var job in _scheduledJobs)
                {
                    DateTime now = DateTime.UtcNow;
                    // 解析 Cron 表達式
                    if (!job.ExeTime.HasValue)
                    {
                        CronExpression cronExpression = CronExpression.Parse(job.CronExpression, CronFormat.IncludeSeconds);
                        // 所有排程共用服務時區解讀 Cron，觸發時間仍以 UTC 比對。
                        job.ExeTime = cronExpression.GetNextOccurrence(now, _timeZone);
                    }

                    if (job.ExeTime <= now)
                    {
                        // 載入並執行指定的 DLL
                        try
                        {
                            //取得現在目錄
                            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory , job.DllName);
                            Assembly assembly = Assembly.LoadFrom(path);
                            Type type = assembly.GetType(job.Namespace);
                            MethodInfo method = type.GetMethod("Run");
                            object instance = Activator.CreateInstance(type);

                            if (method != null)
                            {
                                var taskResult = await Task.Run(() => method.Invoke(instance, null));
                                job.ExeTime = null;
                            }
                        }
                        catch (Exception ex)
                        {
                            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "\\Logs", $"{DateTime.Now.ToString("yyyyMMdd")}-Error.txt");
                            File.AppendAllText(path, ex.ToString() + Environment.NewLine);
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// Represents a scheduled job.
    /// </summary>
    public class ScheduledJob
    {
        //public string DllPath { get; set; }
        /// <summary>
        /// Gets or sets the namespace of the job.
        /// </summary>
        public string Namespace { get; set; }

        /// <summary>
        /// Gets or sets the name of the DLL.
        /// </summary>
        public string DllName { get; set; }

        /// <summary>
        /// Gets or sets the cron expression for scheduling the job.
        /// </summary>
        public string CronExpression { get; set; }

        /// <summary>
        /// Gets or sets the next execution time of the job.
        /// </summary>
        public DateTime? ExeTime { get; set; }
    }
}
