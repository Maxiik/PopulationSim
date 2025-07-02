using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Models;
using System;
using System.Windows;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Text.Json;
using System.IO;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using System.Threading.Tasks;

namespace PopulationSim.WPF.ViewModels;

/// <summary>
/// Main ViewModel for the application. Acts as the controller 
/// between the the UI and the the Core logic.
/// Implements INotifyPropertyChanged to support WPF's Data Binding system.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    // Private fields for services that are injected via Dependency Injection.
    private readonly ISimulationService _simulationService;
    private readonly IDataLoader _dataLoader;

    #region Public Properties for UI Binding

    // --- Properties for Data Display ---
    public int CurrentYear => _simulationService.CurrentYear;
    public int CurrentPopulation => _simulationService.PopulationCount;
    public int Births => _simulationService.LastYearBirths;
    public int Deaths => _simulationService.LastYearDeaths;

    // --- Properties for Control Panels (Sandbox and RealData) ---
    public int InitialPopulation { get => _simulationService.Parameters.InitialPopulation; set { _simulationService.Parameters.InitialPopulation = value; OnPropertyChanged(); } }
    public double BirthRate { get => _simulationService.Parameters.BirthRate; set { _simulationService.Parameters.BirthRate = value; OnPropertyChanged(); } }
    public double DeathRate { get => _simulationService.Parameters.DeathRate; set { _simulationService.Parameters.DeathRate = value; OnPropertyChanged(); } }
    public int NetMigration { get => _simulationService.Parameters.NetMigration; set { _simulationService.Parameters.NetMigration = value; OnPropertyChanged(); } }
    public int MeanLifeExpectancy { get => _simulationService.Parameters.MeanLifeExpectancy; set { _simulationService.Parameters.MeanLifeExpectancy = value; OnPropertyChanged(); } }
    public int MigrationModifier { get => _simulationService.Parameters.MigrationModifier; set { _simulationService.Parameters.MigrationModifier = value; OnPropertyChanged(); } }
    public double FertilityModifier { get => _simulationService.Parameters.FertilityModifier; set { _simulationService.Parameters.FertilityModifier = value; OnPropertyChanged(); } }
    public double MortalityModifier { get => _simulationService.Parameters.MortalityModifier; set { _simulationService.Parameters.MortalityModifier = value; OnPropertyChanged(); } }

    // --- Properties for UI State Management ---
    private SimulationMode _currentMode = SimulationMode.Sandbox;

    /// <summary>
    /// Tracks the current simulation mode and controls panel visibility in the UI via DataTriggers.
    /// </summary>
    public SimulationMode CurrentMode { get => _currentMode; private set { if (_currentMode == value) return; _currentMode = value; OnPropertyChanged(); } }

    private bool _isBusy;

    /// <summary>
    /// Indicates if the application is performing a long-running operation (loading or simulating).
    /// Used to disable UI controls via DataTriggers and the command's CanExecute predicate.
    /// </summary>
    public bool IsBusy { get => _isBusy; set { if (_isBusy == value) return; _isBusy = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); } }

    // --- Commands and Data for Charts ---
    public ICommand NextYearCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SaveParametersCommand { get; }
    public ICommand LoadParametersCommand { get; }
    public ICommand SwitchToSandboxModeCommand { get; }
    public ISeries[] Series { get; set; }

    public ISeries[] AgeDistributionSeries { get; set; }

    private ChartType _selectedChartType = ChartType.PopulationOverTime;
    public ChartType SelectedChartType
    {
        get => _selectedChartType;
        private set { _selectedChartType = value; OnPropertyChanged(); }
    }

    public ICommand SelectPopulationChartCommand { get; }

    public ICommand SelectAgeDistributionChartCommand { get; }

    public Axis[] XAxes { get; set; } = { new Axis() };
    private ObservableCollection<double> _populationHistory;

    #endregion

    /// <summary>
    /// Constructor for the MainViewModel. It receives its dependencies
    /// via Constructor Injection from the DI container configured in App.xaml.cs.
    /// </summary>
    public MainViewModel(ISimulationService simulationService, IDataLoader dataLoader)
    {
        _simulationService = simulationService;
        _dataLoader = dataLoader;

        // Initialize data collections for the charts
        _populationHistory = new ObservableCollection<double>();
        Series = new ISeries[]
        {
            new LineSeries<double> { Values = _populationHistory, Name = "Population", Fill = null, GeometrySize = 4, LineSmoothness = 0.5 }
        };

        var ageSeries = new ColumnSeries<int>
        {
            Name = "People"
        };
        AgeDistributionSeries = new ISeries[] { ageSeries };

        // Initialize commands, linking them to their execution methods and CanExecute logic
        SelectPopulationChartCommand = new RelayCommand(() => SelectedChartType = ChartType.PopulationOverTime, () => !IsBusy);
        SelectAgeDistributionChartCommand = new RelayCommand(() => SelectedChartType = ChartType.AgeDistribution, () => !IsBusy);

        NextYearCommand = new AsyncRelayCommand(ExecuteNextYear, () => !IsBusy);
        LoadParametersCommand = new AsyncRelayCommand(ExecuteLoad, () => !IsBusy);
        ResetCommand = new RelayCommand(ExecuteReset, () => !IsBusy);
        SaveParametersCommand = new RelayCommand(ExecuteSave, () => !IsBusy);
        SwitchToSandboxModeCommand = new RelayCommand(ExecuteSwitchToSandbox, () => !IsBusy);

        // Set the initial state of the simulation
        ExecuteReset();
    }

    #region Command Execution Methods

    /// <summary>
    /// Asynchronously executes one step of the simulation.
    /// </summary>
    private async Task ExecuteNextYear()
    {
        IsBusy = true; // Block the UI
        try
        {
            // Await the long-running simulation task without freezing the UI
            await _simulationService.RunYearStepAsync();

            // Once complete, update all UI properties and charts
            UpdateAllProperties();
            _populationHistory.Add(_simulationService.PopulationCount);
            UpdateAgeDistributionChart();
        }
        finally { IsBusy = false; } // Always unblock the UI
    }

    /// <summary>
    /// Asynchronously starts the process of loading, parsing, and setting up real data from a file.
    /// </summary>
    private async Task ExecuteLoad()
    {
        var ofd = new OpenFileDialog() { Filter = "JSON Data File|*.json", Title = "Load file" };
        if (ofd.ShowDialog() != true) return;

        IsBusy = true;
        try
        {
            var loadedParams = await _dataLoader.LoadParametersFromFileAsync(ofd.FileName);

            // Pass the complete, complex parameter object to the simulation service
            _simulationService.Parameters = loadedParams;

            // Update the UI controls to show the new average/summary values
            RefreshParametersOnUI();

            // Reset the simulation with the new real data
            ExecuteReset();

            // Switch the UI to the "RealData" panel
            CurrentMode = SimulationMode.RealData;
        }
        catch (JsonException jsonEx)
        {
            MessageBox.Show($"Error parsing the data file. Please check the file format.\nDetails: {jsonEx.Message}", "Parsing Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (IOException ioEx)
        {
            MessageBox.Show($"Error reading the file from disk.\nDetails: {ioEx.Message}", "File Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An unexpected error occurred:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { IsBusy = false; }
    }

    /// <summary>
    /// Switches the application back to the simple Sandbox mode.
    /// </summary>
    private void ExecuteSwitchToSandbox()
    {
        // Create a new, clean set of default parameters
        _simulationService.Parameters = new SimulationParameters();
        RefreshParametersOnUI();
        ExecuteReset();
        CurrentMode = SimulationMode.Sandbox;
    }

    /// <summary>
    /// Resets the simulation using the current parameters and refreshes all charts.
    /// </summary>
    private void ExecuteReset()
    {
        _simulationService.Reset();
        UpdateAllProperties();

        // Reset chart data
        _populationHistory.Clear();
        if (_simulationService.PopulationCount > 0) _populationHistory.Add(_simulationService.PopulationCount);
        UpdateAgeDistributionChart();
    }

    /// <summary>
    /// Saves the current set of simulation parameters to a JSON file.
    /// </summary>
    private void ExecuteSave()
    {
        var sfd = new SaveFileDialog() { Filter = "JSON File|*.json", Title = "Save Simulation Parameters", FileName = $"params_{DateTime.Now:ddMMyyyyHHmmss}.json" };
        if (sfd.ShowDialog() == true)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_simulationService.Parameters, options);
            File.WriteAllText(sfd.FileName, jsonString);
        }
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Calculates the current age structure of the population and updates the data for the column chart.
    /// </summary>
    private void UpdateAgeDistributionChart()
    {
        // Get a copy of the current population list from the simulation service
        var currentPopulation = _simulationService.GetCurrentPopulation().ToList();

        if (!currentPopulation.Any())
        {
            if (AgeDistributionSeries.FirstOrDefault() is ColumnSeries<int> series)
            {
                series.Values = new int[0];
            }
            return;
        }

        // Logic to group population into 10-year age brackets
        const int bracketSize = 10;
        const int maxAge = 110;
        var bracketCount = (int)Math.Ceiling((double)maxAge / bracketSize);
        var labels = new string[bracketCount];
        var populationByBracket = new int[bracketCount];

        for (int i = 0; i < bracketCount; i++)
        {
            labels[i] = $"{i * bracketSize}-{(i * bracketSize) + bracketSize - 1}";
        }

        foreach (var person in currentPopulation)
        {
            int bracketIndex = person.Age / bracketSize;
            if (bracketIndex >= 0 && bracketIndex < bracketCount)
            {
                populationByBracket[bracketIndex]++;
            }
        }

        // Update the chart series and axis labels
        if (AgeDistributionSeries.FirstOrDefault() is ColumnSeries<int> colSeries)
        {
            colSeries.Values = populationByBracket;
        }
        if (XAxes.FirstOrDefault() is Axis xAxis)
        {
            xAxis.Labels = labels;
        }
        OnPropertyChanged(nameof(XAxes)); // Notifikujeme UI
    }

    /// <summary>
    /// Notifies the UI to refresh all parameter-bound controls after loading new data.
    /// </summary>
    private void RefreshParametersOnUI()
    {
        OnPropertyChanged(nameof(InitialPopulation));
        OnPropertyChanged(nameof(BirthRate));
        OnPropertyChanged(nameof(DeathRate));
        OnPropertyChanged(nameof(NetMigration));
        OnPropertyChanged(nameof(MeanLifeExpectancy));
        OnPropertyChanged(nameof(MigrationModifier));
        OnPropertyChanged(nameof(FertilityModifier));
        OnPropertyChanged(nameof(MortalityModifier));
    }

    /// <summary>
    /// Notifies the UI to refresh all simulation state displays (year, total population, etc.).
    /// </summary>
    private void UpdateAllProperties()
    {
        OnPropertyChanged(nameof(CurrentYear));
        OnPropertyChanged(nameof(CurrentPopulation));
        OnPropertyChanged(nameof(Births));
        OnPropertyChanged(nameof(Deaths));
    }

    #endregion

    #region INotifyPropertyChanged Implementation

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    #endregion
}