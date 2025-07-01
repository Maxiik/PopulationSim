using PopulationSim.Core.DTOs;
using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace PopulationSim.Core.Services;

/// <summary>
/// Service responsible for loading and transformation of demographic data from external file.
/// Implements IDataLoader interface
/// </summary>
public class DataLoader : IDataLoader
{
    /// <summary>
    /// Loads JSON file, parses it and creates fully configured SimulationParameters object.
    /// </summary>
    /// <param name="filePath">Path to JSON file.</param>
    /// <returns>Returns SimulationParameters object.</returns>
    /// <exception cref="Fails to parse data."></exception>
    public SimulationParameters LoadParametersFromFile(string filePath)
    {
        // standard I/O 
        string jsonContent = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var dataFile = JsonSerializer.Deserialize<PopulationDataFile>(jsonContent, options);

        // throws an exception if it fails to read the JSON file
        if (dataFile == null) throw new Exception("Failed to parse the data file.");

        var initialPopulationList = new List<Person>();
        if (dataFile.InitialPopulation != null)
        {
            // creates new person class for each men and women in population
            foreach (var entry in dataFile.InitialPopulation)
            {
                for (int i = 0; i < entry.Men; i++) initialPopulationList.Add(new Person(entry.Age, Gender.Male));
                for (int i = 0; i < entry.Women; i++) initialPopulationList.Add(new Person(entry.Age, Gender.Female));
            }
        }

        // throws mortality and fertility data to dictionaries for quick lookup 
        var maleMortality = dataFile.MaleMortalityRates?.ToDictionary(e => e.Age, e => e.Qx) ?? new Dictionary<int, double>();
        var femaleMortality = dataFile.FemaleMortalityRates?.ToDictionary(e => e.Age, e => e.Qx) ?? new Dictionary<int, double>();
        var fertility = dataFile.AgeSpecificFertilityRates?.ToDictionary(e => e.Age, e => e.Rate) ?? new Dictionary<int, double>();

        // returns fully configured SimulationParameters object
        return new SimulationParameters
        {
            InitialPopulationList = initialPopulationList,
            MaleMortalityRates = maleMortality,
            FemaleMortalityRates = femaleMortality,
            AgeSpecificFertilityRates = fertility,
            InitialPopulation = initialPopulationList.Count,
            DeathRate = maleMortality.Values.Any() ? maleMortality.Values.Average() : 0.01,
            BirthRate = fertility.Values.Any() ? fertility.Values.Sum() : 0.02
        };
    }
}