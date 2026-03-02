using Devices.Domain.Devices;
using Devices.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Devices.Api.Devices;

public sealed class DeviceService
{
    private readonly DevicesDbContext _context;

    public DeviceService(DevicesDbContext context) => _context = context;

    public async Task<Device> CreateAsync(string name, string brand, DeviceState state, CancellationToken ct)
    {
        var device = new Device(name, brand, state);
        _context.Devices.Add(device);
        await _context.SaveChangesAsync(ct);
        return device;
    }

    public async Task<Device?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.Devices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<List<Device>> GetAllAsync(string? brand, DeviceState? state, CancellationToken ct)
    {
        IQueryable<Device> q = _context.Devices.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(brand))
            q = q.Where(x => x.Brand == brand.Trim());

        if (state is not null)
            q = q.Where(x => x.State == state.Value);

        return await q.OrderBy(x => x.CreationTime).ToListAsync(ct);
    }

    // PUT (full update): CreationTime cannot be updated (we just never touch it)
    // Name/Brand cannot be updated if device is in-use
    public async Task<Device?> UpdateAsync(Guid id, string name, string brand, DeviceState state, CancellationToken ct)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (device is null) return null;

        if (device.State == DeviceState.InUse)
        {
            // Rule: name/brand cannot be updated when in-use
            // If caller tries to change them, reject
            if (!string.Equals(device.Name, name?.Trim(), StringComparison.Ordinal) ||
                !string.Equals(device.Brand, brand?.Trim(), StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Name and brand cannot be updated when the device is in use.");
            }
        }
        else
        {
            device.SetNameAndBrand(name, brand);
        }

        device.SetState(state);

        await _context.SaveChangesAsync(ct);
        return device;
    }

    // PATCH (partial update): same rules as above
    public async Task<Device?> PatchAsync(Guid id, string? name, string? brand, DeviceState? state, CancellationToken ct)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (device is null) return null;

        if (device.State == DeviceState.InUse)
        {
            if (name is not null && !string.Equals(device.Name, name.Trim(), StringComparison.Ordinal))
                throw new InvalidOperationException("Name and brand cannot be updated when the device is in use.");

            if (brand is not null && !string.Equals(device.Brand, brand.Trim(), StringComparison.Ordinal))
                throw new InvalidOperationException("Name and brand cannot be updated when the device is in use.");
        }
        else
        {
            if (name is not null || brand is not null)
                device.SetNameAndBrand(name ?? device.Name, brand ?? device.Brand);
        }

        if (state is not null)
            device.SetState(state.Value);

        await _context.SaveChangesAsync(ct);
        return device;
    }

    // Rule: In-use devices cannot be deleted
    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (device is null) return false;

        if (device.State == DeviceState.InUse)
            throw new InvalidOperationException("In-use devices cannot be deleted.");

        _context.Devices.Remove(device);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}