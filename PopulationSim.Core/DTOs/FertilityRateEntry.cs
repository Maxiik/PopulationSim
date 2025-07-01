using System.Text.Json.Serialization;
namespace PopulationSim.Core.DTOs;

/// <summary>
/// Part of JSON file that represents fertility rates with properties:
///  { "age": (int), "rate": (double) },
/// </summary>
public class FertilityRateEntry
{
    [JsonPropertyName("age")]
    public int Age { get; set; }
    [JsonPropertyName("rate")]
    public double Rate { get; set; }
}