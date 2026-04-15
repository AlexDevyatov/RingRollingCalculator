namespace WebApplication1.Domain.Models;

public sealed class RingDrawing
{
    public decimal OuterDiameterMm { get; init; }

    public decimal InnerDiameterMm { get; init; }

    public decimal ViewBoxSize { get; init; }

    public decimal Center { get; init; }

    public decimal OuterRadius { get; init; }

    public decimal InnerRadius { get; init; }
}
