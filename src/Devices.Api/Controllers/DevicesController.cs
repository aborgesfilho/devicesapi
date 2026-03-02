using Devices.Api.Contracts;
using Devices.Api.Devices;
using Devices.Domain.Devices;
using Microsoft.AspNetCore.Mvc;

namespace Devices.Api.Controllers;

[ApiController]
[Route("api/devices")]
public sealed class DevicesController : ControllerBase
{
    private readonly DeviceService _service;

    public DevicesController(DeviceService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<DeviceResponse>> Create([FromBody] CreateDeviceRequest request, CancellationToken ct)
    {
        var device = await _service.CreateAsync(request.Name, request.Brand, request.State, ct);
        return CreatedAtAction(nameof(GetById), new { id = device.Id }, ToResponse(device));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DeviceResponse>> GetById(Guid id, CancellationToken ct)
    {
        var device = await _service.GetByIdAsync(id, ct);
        return device is null ? NotFound() : Ok(ToResponse(device));
    }

    // Filters:
    // GET /api/devices?brand=Apple
    // GET /api/devices?state=InUse
    [HttpGet]
    public async Task<ActionResult<List<DeviceResponse>>> GetAll([FromQuery] string? brand, [FromQuery] DeviceState? state, CancellationToken ct)
    {
        var devices = await _service.GetAllAsync(brand, state, ct);
        return Ok(devices.Select(ToResponse).ToList());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DeviceResponse>> Update(Guid id, [FromBody] UpdateDeviceRequest request, CancellationToken ct)
    {
        try
        {
            var device = await _service.UpdateAsync(id, request.Name, request.Brand, request.State, ct);
            return device is null ? NotFound() : Ok(ToResponse(device));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<DeviceResponse>> Patch(Guid id, [FromBody] PatchDeviceRequest request, CancellationToken ct)
    {
        try
        {
            var device = await _service.PatchAsync(id, request.Name, request.Brand, request.State, ct);
            return device is null ? NotFound() : Ok(ToResponse(device));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    private static DeviceResponse ToResponse(Device d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Brand = d.Brand,
        State = d.State,
        CreationTime = d.CreationTime
    };
}