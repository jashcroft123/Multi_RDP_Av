using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.DependencyInjection;
using Logging;
using Logging.UI;
using Microsoft.Extensions.DependencyInjection;
using MultiRDP.Services;
using MultiRDP.ViewModels;
using MultiRDP.Views;
using Serilog;
using Serilog.Events;

namespace MultiRDP
{
    public class App : Application
    {
        public override void Initialize()
        {
            CreateLogger();
            AvaloniaXamlLoader.Load(this);
        }



        public override void OnFrameworkInitializationCompleted()
        {
            // Configure DI container
            ConfigureServices();

            switch (ApplicationLifetime)
            {
                case IClassicDesktopStyleApplicationLifetime desktop:
                    desktop.Exit += (s, e) => Log.CloseAndFlush();
                    DisableAvaloniaDataAnnotationValidation();
                    var shellVm = ActivatorUtilities.CreateInstance<ShellViewModel>(Ioc.Default);
                    var shell = new ShellView()
                    {
                        DataContext = shellVm
                    };

                    var mainWindow = new MainWindow
                    {
                        Content = shell
                    };
                    desktop.MainWindow = mainWindow;
                    break;
                // case ISingleViewApplicationLifetime singleViewPlatform:
                //     singleViewPlatform.MainView = new MainView
                //     {
                //         DataContext = new MainViewModel()
                //     };
                //     break;
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection()
                // Logging
                .AddSingleton<ILogger>(Log.Logger)

                // ViewModels
                .AddSingleton<HeaderViewModel>()
                .AddSingleton<FooterViewModel>()
                .AddSingleton<MainViewModel>()
                .AddSingleton<ExceptionViewerViewModel>()

                // Services
                .AddSingleton<IScreenService, ScreenService>()
                .BuildServiceProvider();

            Ioc.Default.ConfigureServices(services);
        }
        private void CreateLogger()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Logger(cfg => cfg
                    .Filter.ByIncludingOnly(log => log.Level == LogEventLevel.Error)
                    .WriteTo.Sink(new MessengeSink()))
                .WriteTo.File(
                    $"{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Logs")}/log.txt",
                    fileSizeLimitBytes: 5 * 1024 * 1024,
                    retainedFileCountLimit: 5,
                    rollOnFileSizeLimit: true,
                    shared: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1))
                .CreateLogger();

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Log.Fatal(e.ExceptionObject as Exception, "Unhandled exception occurred.");
                Log.CloseAndFlush();
            };
        }
        private void DisableAvaloniaDataAnnotationValidation()
        {
            var pluginsToRemove = BindingPlugins.DataValidators
                .OfType<DataAnnotationsValidationPlugin>()
                .ToArray();

            foreach (var plugin in pluginsToRemove)
                BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}