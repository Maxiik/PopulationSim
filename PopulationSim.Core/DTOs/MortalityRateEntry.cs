using System.Text.Json.Serialization;
namespace PopulationSim.Core.DTOs;
public class MortalityRateEntry
{
    [JsonPropertyName("age")]
    public int Age { get; set; }
    [JsonPropertyName("qx")]
    public double Qx { get; set; }
}