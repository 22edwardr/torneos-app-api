using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;

public class Score
{
    [JsonPropertyName("Winner")]
    public String? Winner {get; set;}
    [JsonPropertyName("fullTime")]
    public ScoreFullTime? FullTime {get; set;}
}