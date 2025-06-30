using PopulationSim.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PopulationSim.Core.Interfaces;

public interface ISimulationService
{
    Task RunYearStepAsync();
    void Reset();
    int CurrentYear { get; }
    int LastYearBirths { get; }
    int LastYearDeaths { get; }
    int PopulationCount { get; }
    SimulationParameters Parameters { get; set; }
}