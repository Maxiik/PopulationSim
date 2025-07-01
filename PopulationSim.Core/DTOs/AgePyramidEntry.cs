using System.Text.Json.Serialization;
namespace PopulationSim.Core.DTOs;

/// <summary>
/// Part of JSON file that represents age pyramid with properties:
///  { "age": (int), "men": (int), "women": (int) },
/// </summary>
public class AgePyramidEntry
{
    [JsonPropertyName("age")]
    public int Age { get; set; }
    [JsonPropertyName("men")]
    public int Men { get; set; }
    [JsonPropertyName("women")]
    public int Women { get; set; }
}