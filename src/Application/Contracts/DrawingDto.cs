namespace WebApplication1.Application.Contracts;

public sealed class DrawingDto
{
    public ForgingDrawingScenarioDto WithoutSample { get; init; } = new();

    public ForgingDrawingScenarioDto WithSample { get; init; } = new();
}
