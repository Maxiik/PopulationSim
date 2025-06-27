
namespace PopulationSim.Core.Models;
public class SimulationParameters
{
    public int InitialPopulation { get; set; } = 1000;
    public double BirthRate { get; set; } = 0.02;
    public double DeathRate { get; set; } = 0.01;
    public int NetMigration { get; set; } = 5;
    public int MeanLifeExpectancy { get; set; } = 80;
}