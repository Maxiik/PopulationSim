using PopulationSim.WPF.ViewModels;
using System.Windows;

namespace PopulationSim.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml.
/// In the MVVM pattern, this code-behind file should contain minimal logic.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes a new instance of the MainWindow.
    /// </summary>
    /// <param name="viewModel">The MainViewModel instance, provided by the Dependency Injection container.</param>
    public MainWindow(MainViewModel viewModel)
    {
        // Auto-generated method parses the XAML file and creates the UI controls.
        // Must be the first call in the constructor.
        InitializeComponent();

        // This is the core of MVVM: setting the DataContext of the window to the ViewModel.
        // All {Binding} expressions in the XAML will now resolve to properties on this viewModel object.
        DataContext = viewModel;
    }
}