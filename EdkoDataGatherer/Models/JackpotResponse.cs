using System.Text.Json.Serialization;

namespace EdkoDataGatherer.Models;

public class JackpotResponse
{
    [JsonPropertyName("jackpotValue")]
    public decimal JackpotValue { get; set; }

    [JsonPropertyName("jackpotPlusValue")]
    public decimal? JackpotPlusValue { get; set; }

    [JsonPropertyName("closestDraw")]
    public DateTimeOffset? ClosestDraw { get; set; }
}
