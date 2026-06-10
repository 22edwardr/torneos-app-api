using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;

public class Competition
{
    [JsonPropertyName("id")]
    public long? Id {get; set;}

    [JsonPropertyName("name")]
    public string? Name {get; set;}

}