namespace TourCore.Domain.Services.Entities;

public sealed class ExcursionTransport
{
    public int ExcursionId { get; private set; }
    public int TransportId { get; private set; }

    internal ExcursionTransport(int transportId)
    {
        TransportId = transportId;
    }
}
