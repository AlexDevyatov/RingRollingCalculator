namespace WebApplication1.Application.Contracts;

public sealed class CalculationResultDto
{
    public decimal H1 { get; init; }

    public decimal H2 { get; init; }

    public decimal FinalInnerDiameterMm { get; init; }

    public decimal AverageDiameterMm { get; init; }

    public decimal RadialReductionPercent { get; init; }

    public decimal EstimatedVolumeMm3 { get; init; }

    public decimal Allowance { get; init; }

    public decimal LimitDeviation { get; init; }

    public string Recommendation { get; init; } = string.Empty;

    public DrawingDto Drawing { get; init; } = new();
}
