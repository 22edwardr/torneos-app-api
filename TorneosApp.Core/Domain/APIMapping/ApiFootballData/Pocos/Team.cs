using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;

public class Team
{
    [JsonPropertyName("id")]
    public long? Id {get; set;}
    [JsonPropertyName("name")]
    public string? Name {get; set;}
    [JsonPropertyName("crest")]
    public string? Crest {get; set;}
}