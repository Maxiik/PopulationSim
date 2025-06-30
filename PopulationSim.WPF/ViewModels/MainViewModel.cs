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
using System.Threading.Tasks;

namespace PopulationSim.WPF.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ISimulationService _simulationService;
    private readonly IDataLoader _dataLoader;

    // --- Vlastnosti pre zobrazenie dát ---
    public int CurrentYear => _simulationService.CurrentYear;
    public int CurrentPopulation => _simulationService.PopulationCount;
    public int Births => _simulationService.LastYearBirths;
    public int Deaths => _simulationService.LastYearDeaths;

    // --- Vlastnosti pre Sandbox a "What-If" panely ---
    public int InitialPopulation { get => _simulationService.Parameters.InitialPopulation; set { _simulationService.Parameters.InitialPopulation = value; OnPropertyChanged(); } }
    public double BirthRate { get => _simulationService.Parameters.BirthRate; set { _simulationService.Parameters.BirthRate = value; OnPropertyChanged(); } }
    public double DeathRate { get => _simulationService.Parameters.DeathRate; set { _simulationService.Parameters.DeathRate = value; OnPropertyChanged(); } }
    public int NetMigration { get => _simulationService.Parameters.NetMigration; set { _simulationService.Parameters.NetMigration = value; OnPropertyChanged(); } }
    public int MeanLifeExpectancy { get => _simulationService.Parameters.MeanLifeExpectancy; set { _simulationService.Parameters.MeanLifeExpectancy = value; OnPropertyChanged(); } }
    public int MigrationModifier { get => _simulationService.Parameters.MigrationModifier; set { _simulationService.Parameters.MigrationModifier = value; OnPropertyChanged(); } }
    public double FertilityModifier { get => _simulationService.Parameters.FertilityModifier; set { _simulationService.Parameters.FertilityModifier = value; OnPropertyChanged(); } }
    public double MortalityModifier { get => _simulationService.Parameters.MortalityModifier; set { _simulationService.Parameters.MortalityModifier = value; OnPropertyChanged(); } }

    // --- Vlastnosť pre riadenie stavu UI ---
    private SimulationMode _currentMode = SimulationMode.Sandbox;
    public SimulationMode CurrentMode { get => _currentMode; private set { if (_currentMode == value) return; _currentMode = value; OnPropertyChanged(); } }

    private bool _isBusy;
    public bool IsBusy { get => _isBusy; set { if (_isBusy == value) return; _isBusy = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); } }

    // --- Príkazy a dáta pre graf ---
    public ICommand NextYearCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SaveParametersCommand { get; }
    public ICommand LoadParametersCommand { get; }
    public ICommand SwitchToSandboxModeCommand { get; }
    public ISeries[] Series { get; set; }
    private ObservableCollection<double> _populationHistory;

    public MainViewModel(ISimulationService simulationService, IDataLoader dataLoader)
    {
        _simulationService = simulationService;
        _dataLoader = dataLoader;

        _populationHistory = new ObservableCollection<double>();
        Series = new ISeries[] { new LineSeries<double> { Values = _populationHistory, Name = "Population", Fill = null, GeometrySize = 4, LineSmoothness = 0.5 } };

        NextYearCommand = new AsyncRelayCommand(ExecuteNextYear, () => !IsBusy);
        LoadParametersCommand = new AsyncRelayCommand(ExecuteLoad, () => !IsBusy);
        ResetCommand = new RelayCommand(ExecuteReset, () => !IsBusy);
        SaveParametersCommand = new RelayCommand(ExecuteSave, () => !IsBusy);
        SwitchToSandboxModeCommand = new RelayCommand(ExecuteSwitchToSandbox, () => !IsBusy);

        ExecuteReset();
    }

    private async Task ExecuteNextYear()
    {
        IsBusy = true;
        try {
            await _simulationService.RunYearStepAsync();
            UpdateAllProperties();
            _populationHistory.Add(_simulationService.PopulationCount);
        } finally { IsBusy = false; }
    }

    private async Task ExecuteLoad()
    {
        var ofd = new OpenFileDialog() { Filter = "JSON Data File|*.json", Title = "Load file" };
        if (ofd.ShowDialog() != true) return;

        IsBusy = true;
        try {
            var loadedParams = _dataLoader.LoadParametersFromFile(ofd.FileName);
            _simulationService.Parameters = loadedParams;
            RefreshParametersOnUI();
            ExecuteReset();
            CurrentMode = SimulationMode.RealData;
        }
        catch (Exception ex) {
            MessageBox.Show($"Error with handling file data:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { IsBusy = false; }
    }
    
    private void ExecuteSwitchToSandbox()
    {
        _simulationService.Parameters = new SimulationParameters();
        RefreshParametersOnUI();
        ExecuteReset();
        CurrentMode = SimulationMode.Sandbox; // PREPNEME REŽIM SPÄŤ
    }

    private void ExecuteReset()
    {
        _simulationService.Reset();
        UpdateAllProperties();
        _populationHistory.Clear();
        if(_simulationService.PopulationCount > 0) _populationHistory.Add(_simulationService.PopulationCount);
    }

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

    private void UpdateAllProperties()
    {
        OnPropertyChanged(nameof(CurrentYear));
        OnPropertyChanged(nameof(CurrentPopulation));
        OnPropertyChanged(nameof(Births));
        OnPropertyChanged(nameof(Deaths));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}