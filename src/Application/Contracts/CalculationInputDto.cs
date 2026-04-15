namespace WebApplication1.Application.Contracts;

public sealed class CalculationInputDto
{
    public decimal InitialOuterDiameterMm { get; init; }

    public decimal InitialInnerDiameterMm { get; init; }

    public decimal FinalOuterDiameterMm { get; init; }

    public decimal HeightMm { get; init; }

    public decimal WallThicknessMm { get; init; }

    public decimal MaterialCoefficient { get; init; }
}
