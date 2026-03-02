using Devices.Domain.Devices;

namespace Devices.Api.Contracts;

public sealed class DeviceResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Brand { get; init; } = string.Empty;
    public DeviceState State { get; init; }
    public DateTimeOffset CreationTime { get; init; }
}