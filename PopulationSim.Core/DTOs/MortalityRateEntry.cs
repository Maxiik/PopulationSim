using System.Text.Json.Serialization;
namespace PopulationSim.Core.DTOs;

/// <summary>
/// Part of JSON file that represents mortality rates with properties:
///  { "age": (int), "qx": (double) },
/// </summary>
public class MortalityRateEntry
{
    [JsonPropertyName("age")]
    public int Age { get; set; }
    [JsonPropertyName("qx")]
    public double Qx { get; set; }
}