namespace WebApplication1.Domain.Models;

public sealed class RingCalculationResult
{
    public decimal FinalInnerDiameterMm { get; init; }

    public decimal AverageDiameterMm { get; init; }

    public decimal RadialReductionPercent { get; init; }

    public decimal EstimatedVolumeMm3 { get; init; }

    public string Recommendation { get; init; } = string.Empty;

    public RingDrawing Drawing { get; init; } = new();
}
