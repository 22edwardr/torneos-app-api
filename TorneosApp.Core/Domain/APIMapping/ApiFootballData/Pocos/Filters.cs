using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;

public class Filters
{
    [JsonPropertyName("season")]
    public int? Season {get; set;}
}