using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Models;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Text.Json;
using System.IO;
using Microsoft.Win32;

namespace PopulationSim.WPF.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ISimulationService _simulationService;

    public int CurrentYear => _simulationService.CurrentYear;
    public int CurrentPopulation => _simulationService.PopulationCount;
    public int Births => _simulationService.LastYearBirths;
    public int Deaths => _simulationService.LastYearDeaths;

    public int InitialPopulation { get => _simulationService.Parameters.InitialPopulation; set { _simulationService.Parameters.InitialPopulation = value; OnPropertyChanged(); } }
    public double BirthRate { get => _simulationService.Parameters.BirthRate; set { _simulationService.Parameters.BirthRate = value; OnPropertyChanged(); } }
    public double DeathRate { get => _simulationService.Parameters.DeathRate; set { _simulationService.Parameters.DeathRate = value; OnPropertyChanged(); } }
    public int NetMigration { get => _simulationService.Parameters.NetMigration; set { _simulationService.Parameters.NetMigration = value; OnPropertyChanged(); } }
    public int MeanLifeExpectancy { get => _simulationService.Parameters.MeanLifeExpectancy; set { _simulationService.Parameters.MeanLifeExpectancy = value; OnPropertyChanged(); } }

    public ICommand NextYearCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SaveParametersCommand { get; }
    public ICommand LoadParametersCommand { get; }

    public MainViewModel(ISimulationService simulationService)
    {
        _simulationService = simulationService;
        NextYearCommand = new RelayCommand(ExecuteNextYear);
        ResetCommand = new RelayCommand(ExecuteReset);
        SaveParametersCommand = new RelayCommand(ExecuteSave);
        LoadParametersCommand = new RelayCommand(ExecuteLoad);
    }

    private void ExecuteNextYear()
    {
        _simulationService.RunYearStep();
        UpdateAllProperties();
    }

    private void ExecuteReset()
    {
        _simulationService.Reset();
        UpdateAllProperties();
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

    private void ExecuteLoad()
    {
        var ofd = new OpenFileDialog() { Filter = "JSON File|*.json", Title = "Load Simulation Parameters" };
        if (ofd.ShowDialog() == true)
        {
            string jsonString = File.ReadAllText(ofd.FileName);
            var loadedParams = JsonSerializer.Deserialize<SimulationParameters>(jsonString);
            if (loadedParams != null)
            {
                _simulationService.Parameters = loadedParams;
                // To update UI controls bound to parameters
                OnPropertyChanged(nameof(InitialPopulation));
                OnPropertyChanged(nameof(BirthRate));
                OnPropertyChanged(nameof(DeathRate));
                OnPropertyChanged(nameof(NetMigration));
                OnPropertyChanged(nameof(MeanLifeExpectancy));

                ExecuteReset();
            }
        }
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