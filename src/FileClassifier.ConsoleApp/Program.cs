using FileClassifier.Application.Services;
using FileClassifier.Domain.Repositories;
using FileClassifier.Domain.Services;
using FileClassifier.Infrastructure.Repositories;
using FileClassifier.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FileClassifier.ConsoleApp;

class Program
{
    static async Task Main(string[] args)
    {
        // 创建主机构建器
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // 注册依赖项
                services.AddScoped<IFileRepository, FileRepository>();
                services.AddScoped<IFileClassificationService, FileClassificationService>();
                services.AddScoped<IFileClassifierApplicationService, FileClassifierApplicationService>();
                services.AddScoped<FileClassifierConsoleApp>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        // 运行应用程序
        var app = host.Services.GetRequiredService<FileClassifierConsoleApp>();
        await app.RunAsync();
    }
}
