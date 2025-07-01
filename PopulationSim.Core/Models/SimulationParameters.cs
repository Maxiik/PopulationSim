namespace PopulationSim.Core.Models;

/// <summary>
/// Aggregates all input parameters into one simulation instance.
/// It's designed that it supports both Sandbox and RealData modes.  
/// </summary>
public class SimulationParameters
{

    // ------ Parameters for SANDBOX and visualization in UI ------
    public int InitialPopulation { get; set; } = 1000;
    public double BirthRate { get; set; } = 0.07;
    public double DeathRate { get; set; } = 0.002;
    public int NetMigration { get; set; } = 5;
    public int MeanLifeExpectancy { get; set; } = 80;

    // ------ Complex Parameters (one can obtain only when uploading a file) ------ 
    // They're nullable, so simulation can recognize in which mode it should run.
    public List<Person>? InitialPopulationList { get; set; }
    public Dictionary<int, double>? MaleMortalityRates { get; set; }
    public Dictionary<int, double>? FemaleMortalityRates { get; set; }
    public Dictionary<int, double>? AgeSpecificFertilityRates { get; set; }

    // ------ Parameters for RealData mode ------
    public int MigrationModifier { get; set; } = 0;
    public double FertilityModifier { get; set; } = 1.0;
    public double MortalityModifier { get; set; } = 1.0;
}