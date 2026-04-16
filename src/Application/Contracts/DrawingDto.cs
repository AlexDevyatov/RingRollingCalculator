namespace WebApplication1.Application.Contracts;

public sealed class DrawingDto
{
    public int OuterDiameterMm { get; init; }

    public int InnerDiameterMm { get; init; }

    public int ViewBoxSize { get; init; }

    public int Center { get; init; }

    public int OuterRadius { get; init; }

    public int InnerRadius { get; init; }
}
