using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;
public class ScoreFullTime
{
    [JsonPropertyName("home")]
    public int? Home {get; set;}
    [JsonPropertyName("away")]
    public int? Away {get; set;}
}