namespace WebApplication1.Domain.Models;

public sealed class RingDrawing
{
    public int OuterDiameterMm { get; init; }

    public int InnerDiameterMm { get; init; }

    public int ViewBoxSize { get; init; }

    public int Center { get; init; }

    public int OuterRadius { get; init; }

    public int InnerRadius { get; init; }
}
