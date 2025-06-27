using PopulationSim.Core.Models;
using System.Collections.Generic;

namespace PopulationSim.Core.Interfaces;

public interface ISimulationService
{
    void RunYearStep();
    void Reset();
    int CurrentYear { get; }
    int LastYearBirths { get; }
    int LastYearDeaths { get; }
    int PopulationCount { get; }
    SimulationParameters Parameters { get; set; }
}