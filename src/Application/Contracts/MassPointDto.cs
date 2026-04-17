namespace WebApplication1.Application.Contracts;

public sealed class MassPointDto
{
    public int Diameter { get; init; }

    public decimal Radius { get; init; }

    public int Height { get; init; }

    public decimal Volume { get; init; }

    public decimal Mass { get; init; }
}
