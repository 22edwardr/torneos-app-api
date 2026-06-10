using System.Text.Json.Serialization;

namespace APIMapping.ApiFootballData.Pocos;

public class ApiFootballDataData
{
    [JsonPropertyName("filters")]
    public Filters? Filters {get; set;}
    [JsonPropertyName("competition")]
    public Competition? Competition {get; set;}
    [JsonPropertyName("matches")]
    public Match[]? Matches {get; set;}
}