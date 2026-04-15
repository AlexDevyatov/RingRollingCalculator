namespace WebApplication1.Application.Contracts;

public sealed class DrawingDto
{
    public decimal OuterDiameterMm { get; init; }

    public decimal InnerDiameterMm { get; init; }

    public decimal ViewBoxSize { get; init; }

    public decimal Center { get; init; }

    public decimal OuterRadius { get; init; }

    public decimal InnerRadius { get; init; }
}
