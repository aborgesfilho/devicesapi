using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices.Domain.Devices;

public sealed class Device
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Brand { get; private set; } = string.Empty;
    public DeviceState State { get; private set; } = DeviceState.Available;

    // Domain rule: cannot be updated after creation
    public DateTimeOffset CreationTime { get; private set; } = DateTimeOffset.UtcNow;

    private Device() { } // EF Core

    public Device(string name, string brand, DeviceState state)
    {
        SetNameAndBrand(name, brand);
        State = state;
        CreationTime = DateTimeOffset.UtcNow;
    }

    public void SetState(DeviceState state) => State = state;

    public void SetNameAndBrand(string name, string brand)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name is required.", nameof(name)) : name.Trim();
        Brand = string.IsNullOrWhiteSpace(brand) ? throw new ArgumentException("Brand is required.", nameof(brand)) : brand.Trim();
    }
}