using Devices.Domain.Devices;

namespace Devices.Api.Contracts;

public sealed class PatchDeviceRequest
{
    public string? Name { get; init; }
    public string? Brand { get; init; }
    public DeviceState? State { get; init; }
}