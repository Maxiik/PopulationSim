
namespace PopulationSim.Core.Models;

public class SimulationParameters
{
    public int InitialPopulation { get; set; } = 1000;
    public double BirthRate { get; set; } = 0.02;
    public double DeathRate { get; set; } = 0.01;
    public int NetMigration { get; set; } = 5;
    public int MeanLifeExpectancy { get; set; } = 80;

    /// <summary>
    /// Detailný zoznam osôb pre počiatočnú populáciu, načítaný z reálnych dát.
    /// </summary>
    public List<Person>? InitialPopulationList { get; set; }

    /// <summary>
    /// Vekovo-špecifické miery úmrtnosti pre mužov (kľúč=vek, hodnota=pravdepodobnosť).
    /// </summary>
    public Dictionary<int, double>? MaleMortalityRates { get; set; }

    /// <summary>
    /// Vekovo-špecifické miery úmrtnosti pre ženy.
    /// </summary>
    public Dictionary<int, double>? FemaleMortalityRates { get; set; }

    /// <summary>
    /// Vekovo-špecifické miery plodnosti pre ženy.
    /// </summary>
    public Dictionary<int, double>? AgeSpecificFertilityRates { get; set; }

    public int MigrationModifier { get; set; } = 0;
    public double FertilityModifier { get; set; } = 1.0;
    public double MortalityModifier { get; set; } = 1.0;
}