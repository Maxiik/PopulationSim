using System;
using System.Windows.Input;

namespace PopulationSim.WPF.ViewModels;

/// <summary>
/// Simple, reusable implementation of ICommand for synchronic operations.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    /// <summary>
    /// Event, that WPF listens to, so it knows when to verify if it can execute command. 
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// Method, that sets if a button is allowed to execute or not.
    /// </summary>
    /// <param name="parameter"></param>
    public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();

    /// <summary>
    /// Method, that executes after pressing a button. 
    /// </summary>
    /// <param name="parameter"></param>
    public void Execute(object? parameter) => _execute();

    /// <summary>
    /// Manually executes event CanExecuteChanged, so that UI can check the state of command. 
    /// </summary>
    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>
/// Upgraded version of ICommand, that can safely work with asynchronous operations (async Task).
/// </summary>
public class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;
    public event EventHandler? CanExecuteChanged { add { CommandManager.RequerySuggested += value; } remove { CommandManager.RequerySuggested -= value; } }
    public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null) { _execute = execute; _canExecute = canExecute; }
    public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();

    /// <summary>
    /// Asynchronously execectues Task after pressing a button.
    /// Using `async void` is correct here because it is a "top-level" event handler.
    /// </summary>
    /// <param name="parameter"></param>
    public async void Execute(object? parameter) => await _execute();
}