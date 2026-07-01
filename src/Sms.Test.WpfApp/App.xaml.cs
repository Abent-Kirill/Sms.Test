using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace Sms.Test.WpfApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var appConfig = configuration.Get<AppConfig>() ?? new AppConfig();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                path: Path.Combine(AppContext.BaseDirectory, "logs", "test-sms-wpf-app-.log"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information("Запуск WPF-приложения. Переменные среды: {Variables}",
            string.Join(", ", appConfig.EnvironmentVariables));

        var viewModel = new MainViewModel(appConfig);
        var window = new MainWindow { DataContext = viewModel };
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("Завершение WPF-приложения.");
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
