using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Logging;
using MultiRDP.Services;
using MultiRDP.ViewModels;
using MultiRDP.Views;
using Serilog;

namespace MultiRDP;

public partial class App : Application
{
    public override void Initialize()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Sink(new MessengeSink())
            .CreateLogger();
        
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var window = new MainWindow();
        var screenService = new ScreenService(window);
        
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                DisableAvaloniaDataAnnotationValidation();
                window.DataContext = new ShellViewModel(new(),new(screenService));
                desktop.MainWindow = window;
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

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}