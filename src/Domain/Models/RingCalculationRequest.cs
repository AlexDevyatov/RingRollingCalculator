namespace WebApplication1.Domain.Models;

public sealed class RingCalculationRequest
{
    public decimal InitialOuterDiameterMm { get; init; }

    public decimal InitialInnerDiameterMm { get; init; }

    public decimal FinalOuterDiameterMm { get; init; }

    public decimal HeightMm { get; init; }

    public decimal WallThicknessMm { get; init; }

    public decimal MaterialCoefficient { get; init; }
}
