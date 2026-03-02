using Devices.Domain.Devices;

namespace Devices.Api.Contracts;

public sealed class CreateDeviceRequest
{
    public string Name { get; init; } = string.Empty;
    public string Brand { get; init; } = string.Empty;
    public DeviceState State { get; init; } = DeviceState.Available;
}