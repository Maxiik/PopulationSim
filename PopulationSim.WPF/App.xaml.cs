using Microsoft.Extensions.DependencyInjection;
using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Services;
using PopulationSim.WPF.ViewModels;
using System.Windows;

namespace PopulationSim.WPF;

/// <summary>
/// Main class of the app. Serves as Entry Point and Configuration centre for Dependency Injection (Composition Root).
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// A service provider (IoC container) that is responsible for creating and providing service instances.
    /// </summary>
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    /// <summary>
    /// Configures and registers all services and dependencies to DI container.
    /// </summary>
    /// <param name="services"></param>
    private void ConfigureServices(IServiceCollection services)
    {
        // We register services with a Singleton lifecycle - for each service
        // only one instance is created, which is used throughout the entire application.

        // When someone requests an ISimulationService, the DI container provides them with an instance of PopulationSimulator.
        services.AddSingleton<ISimulationService, PopulationSimulator>();

        // When someone requests an IDataLoader, they receive an instance of DataLoader.
        services.AddSingleton<IDataLoader, DataLoader>();

        // We also register our main ViewModel.
        services.AddSingleton<MainViewModel>();

        // And the main application window.
        services.AddSingleton<MainWindow>();
    }

    /// <summary>
    /// Method that executes right after the start of an app. 
    /// </summary>
    /// <param name="e"></param>
    protected override void OnStartup(StartupEventArgs e)
    {
        // We ask the DI container to create and provide us with a ready-made MainWindow instance.
        // The container will automatically take care of creating and injecting all its dependencies (MainViewModel, etc.).
        var mainWindow = _serviceProvider.GetService<MainWindow>();

        // Safely display the window.
        mainWindow?.Show();
    }
}
