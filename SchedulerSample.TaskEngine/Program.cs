using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace UOFXTaskEngine
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            await CreateHostBuilder(args).Build().RunAsync();
        }
        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
            return Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    // 載入 appsettings.json 檔案
                    config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                    config.AddJsonFile("TaskEngine.config", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddWindowsService(options =>
                    {
                        options.ServiceName = "_task104";
                    });
                    // 註冊排程服務
                    services.AddHostedService<SchedulerService>();
                });
        }
    }
}