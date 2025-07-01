using PopulationSim.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PopulationSim.Core.Interfaces;

/// <summary>
/// Defines contract for main simulation engine.
/// Provides public API to control and read state of simulation. 
/// </summary>
public interface ISimulationService
{
    /// <summary>
    /// Asynchronously executes one complete step (year) of the simulation.
    /// </summary>
    /// <returns>Task object that represents the running simulation operation.</returns>
    Task RunYearStepAsync();

    /// <summary>
    /// Resets the simulation to default state defined in Parameters object. 
    /// </summary>
    void Reset();

    /// <summary>
    /// Gets the current year of simulation. 
    /// </summary>
    int CurrentYear { get; }

    /// <summary>
    /// Gets the number of births that happened last year. 
    /// </summary>
    int LastYearBirths { get; }

    /// <summary>
    /// Gets the number of deaths that happened last year. 
    /// </summary>
    int LastYearDeaths { get; }

    /// <summary>
    /// Gets the current population count. 
    /// </summary>
    int PopulationCount { get; }

    /// <summary>
    /// Current set of parameters that the simulator is working with.
    /// </summary>
    SimulationParameters Parameters { get; set; }

    IEnumerable<Person> GetCurrentPopulation();
}