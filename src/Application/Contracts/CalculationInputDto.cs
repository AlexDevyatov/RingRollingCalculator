using System.Text.Json.Serialization;

namespace WebApplication1.Application.Contracts;

public sealed class CalculationInputDto
{
    [JsonPropertyName("outerDiameter")]
    public int D { get; init; }

    [JsonPropertyName("innerDiameter")]
    public int d { get; init; }

    [JsonPropertyName("height")]
    public int H { get; init; }

    [JsonPropertyName("x")]
    public int X { get; init; }

    [JsonPropertyName("y")]
    public int Y { get; init; }

    [JsonPropertyName("q")]
    public int Q { get; init; }

    [JsonPropertyName("heatTreatmentAllowanceMm")]
    public int HeatTreatmentAllowanceMm { get; init; }
}
