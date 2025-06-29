using PopulationSim.Core.Models;

namespace PopulationSim.Core.Interfaces;

public interface IDataLoader
{
    SimulationParameters LoadParametersFromFile(string filePath);
}