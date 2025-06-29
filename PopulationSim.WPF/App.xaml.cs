using Microsoft.Extensions.DependencyInjection;
using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Services;
using PopulationSim.WPF.ViewModels;
using System.Windows;

namespace PopulationSim.WPF;

public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ISimulationService, PopulationSimulator>();
        services.AddSingleton<IDataLoader, DataLoader>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        var mainWindow = _serviceProvider.GetService<MainWindow>();
        mainWindow?.Show();
    }
}
