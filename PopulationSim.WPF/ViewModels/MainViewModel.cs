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

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ISimulationService _simulationService;
    private readonly IDataLoader _dataLoader;

    public int CurrentYear => _simulationService.CurrentYear;
    public int CurrentPopulation => _simulationService.PopulationCount;
    public int Births => _simulationService.LastYearBirths;
    public int Deaths => _simulationService.LastYearDeaths;

    public int InitialPopulation { get => _simulationService.Parameters.InitialPopulation; set { _simulationService.Parameters.InitialPopulation = value; OnPropertyChanged(); } }
    public double BirthRate { get => _simulationService.Parameters.BirthRate; set { _simulationService.Parameters.BirthRate = value; OnPropertyChanged(); } }
    public double DeathRate { get => _simulationService.Parameters.DeathRate; set { _simulationService.Parameters.DeathRate = value; OnPropertyChanged(); } }
    public int NetMigration { get => _simulationService.Parameters.NetMigration; set { _simulationService.Parameters.NetMigration = value; OnPropertyChanged(); } }
    public int MeanLifeExpectancy { get => _simulationService.Parameters.MeanLifeExpectancy; set { _simulationService.Parameters.MeanLifeExpectancy = value; OnPropertyChanged(); } }

    public RelayCommand NextYearCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand SaveParametersCommand { get; }
    public RelayCommand LoadParametersCommand { get; }

    public ISeries[] Series { get; set; }
    private ObservableCollection<double> _populationHistory;

    private bool _isBusy;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value) return; // Žiadna zmena, nerobíme nič
            _isBusy = value;
            OnPropertyChanged(); // Oznámime UI, že sa zmenila hodnota IsBusy

            NextYearCommand.RaiseCanExecuteChanged();
            ResetCommand.RaiseCanExecuteChanged();
            SaveParametersCommand.RaiseCanExecuteChanged();
            LoadParametersCommand.RaiseCanExecuteChanged();
        }
    }

    public MainViewModel(ISimulationService simulationService, IDataLoader dataLoader)
    {
        _simulationService = simulationService;
        _dataLoader = dataLoader;

        _populationHistory = new ObservableCollection<double>();
        Series = new ISeries[]
        {
            new LineSeries<double>
            {
                Values = _populationHistory,
                Name = "Population",
                Fill = null,
                GeometrySize = 8,
                LineSmoothness = 1
            }
        };

        NextYearCommand = new RelayCommand(ExecuteNextYear, () => !IsBusy);
        ResetCommand = new RelayCommand(ExecuteReset, () => !IsBusy);
        SaveParametersCommand = new RelayCommand(ExecuteSave, () => !IsBusy);
        LoadParametersCommand = new RelayCommand(ExecuteLoad, () => !IsBusy);

        ExecuteReset();
    }

    private async void ExecuteNextYear()
    {
        IsBusy = true;
        try
        {
            await _simulationService.RunYearStepAsync();
            UpdateAllProperties();
            _populationHistory.Add(_simulationService.PopulationCount);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ExecuteReset()
    {
        _simulationService.Reset();
        UpdateAllProperties();
        _populationHistory.Clear();
        _populationHistory.Add(_simulationService.PopulationCount); 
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
            try
            {
                var loadedParams = _dataLoader.LoadParametersFromFile(ofd.FileName);

                _simulationService.Parameters = loadedParams;
                // To update UI controls bound to parameters
                OnPropertyChanged(nameof(InitialPopulation));
                OnPropertyChanged(nameof(BirthRate));
                OnPropertyChanged(nameof(DeathRate));
                OnPropertyChanged(nameof(NetMigration));
                OnPropertyChanged(nameof(MeanLifeExpectancy));

                ExecuteReset();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error with loading file:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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