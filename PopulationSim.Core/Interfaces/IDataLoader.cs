using PopulationSim.Core.Models;

namespace PopulationSim.Core.Interfaces;

/// <summary>
/// Defines a contract for service, that is responsible for loading
/// and processing external data files to simulation parameters. 
/// </summary>
public interface IDataLoader
{
    /// <summary>
    /// Loads data file, parses it and creates fully configured SimulationParameters object.
    /// </summary>
    /// <param name="filePath">Path to data file. (eg. JSON)</param>
    /// <returns>Fully configured SimulationParameters object.</returns>
    SimulationParameters LoadParametersFromFile(string filePath);
    Task<SimulationParameters> LoadParametersFromFileAsync(string filePath);
}