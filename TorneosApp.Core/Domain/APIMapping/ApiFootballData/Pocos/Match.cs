using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;

public class Match
{
    [JsonPropertyName("id")]
    public long? Id {get; set;}
    [JsonPropertyName("utcDate")]
    public DateTime? UtcDate {get; set;}
    [JsonPropertyName("status")]
    public string? Status {get; set;}
    [JsonPropertyName("stage")]
    public string? Stage {get; set;}
    [JsonPropertyName("homeTeam")]
    public Team? HomeTeam {get; set;}
    [JsonPropertyName("awayTeam")]
    public Team? AwayTeam {get; set;}
    [JsonPropertyName("score")]
    public Score? Score {get; set;}

}