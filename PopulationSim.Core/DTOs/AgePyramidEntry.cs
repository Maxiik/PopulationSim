using System.Text.Json.Serialization;
namespace PopulationSim.Core.DTOs;
public class AgePyramidEntry
{
    [JsonPropertyName("age")]
    public int Age { get; set; }
    [JsonPropertyName("men")]
    public int Men { get; set; }
    [JsonPropertyName("women")]
    public int Women { get; set; }
}