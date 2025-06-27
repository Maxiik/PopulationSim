// PopulationSim.WPF/MainWindow.xaml.cs
using PopulationSim.WPF.ViewModels;
using System.Windows;

namespace PopulationSim.WPF;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}