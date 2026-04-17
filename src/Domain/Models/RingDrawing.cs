namespace WebApplication1.Domain.Models;

public sealed class RingDrawing
{
    public ForgingDrawingScenario WithoutSample { get; init; } = new();

    public ForgingDrawingScenario WithSample { get; init; } = new();
}
