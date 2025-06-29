using System.Text.Json.Serialization;
namespace PopulationSim.Core.DTOs;
public class FertilityRateEntry
{
    [JsonPropertyName("age")]
    public int Age { get; set; }
    [JsonPropertyName("rate")]
    public double Rate { get; set; }
}