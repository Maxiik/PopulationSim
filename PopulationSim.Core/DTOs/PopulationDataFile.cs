using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PopulationSim.Core.DTOs;

/// <summary>
/// Represents root structure of JSON file with demographic data.
/// Properties are mapped on keys in JSON by attributes [JsonPropertyName]
/// </summary>
public class PopulationDataFile
{
    [JsonPropertyName("initialPopulation")]
    public List<AgePyramidEntry>? InitialPopulation { get; set; }
    [JsonPropertyName("maleMortalityRates")]
    public List<MortalityRateEntry>? MaleMortalityRates { get; set; }
    [JsonPropertyName("femaleMortalityRates")]
    public List<MortalityRateEntry>? FemaleMortalityRates { get; set; }
    [JsonPropertyName("ageSpecificFertilityRates")]
    public List<FertilityRateEntry>? AgeSpecificFertilityRates { get; set; }
}