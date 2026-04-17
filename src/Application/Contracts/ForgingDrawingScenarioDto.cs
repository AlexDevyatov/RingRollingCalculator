namespace WebApplication1.Application.Contracts;

public sealed class ForgingDrawingScenarioDto
{
    public int OuterDiameterMm { get; init; }

    public int InnerDiameterMm { get; init; }

    public int HeightMm { get; init; }

    public int ViewBoxWidth { get; init; }

    public int ViewBoxHeight { get; init; }

    public int CenterX { get; init; }

    public int CenterY { get; init; }

    public int HalfHeight { get; init; }

    public int OuterHalfDiameter { get; init; }

    public int InnerHalfDiameter { get; init; }
}
