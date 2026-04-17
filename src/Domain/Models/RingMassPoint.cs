namespace WebApplication1.Domain.Models;

public sealed class RingMassPoint
{
    public int Diameter { get; init; }

    public decimal Radius { get; init; }

    public int Height { get; init; }

    public decimal Volume { get; init; }

    public decimal Mass { get; init; }
}
