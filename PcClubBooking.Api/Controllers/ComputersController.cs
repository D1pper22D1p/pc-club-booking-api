using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcClubBooking.Application.Computers;

namespace PcClubBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComputersController : ControllerBase
{
    private readonly ComputerService _computerService;

    public ComputersController(ComputerService computerService) => _computerService = computerService;

    [HttpGet]
    public async Task<ActionResult<List<ComputerDto>>> GetAll(CancellationToken ct)
    {
        var computers = await _computerService.GetAllAsync(ct);
        return Ok(computers);
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<ComputerDto>>> GetAvailable(
        [FromQuery] DateTime startUtc,
        [FromQuery] DateTime endUtc,
        CancellationToken ct)
    {
        var computers = await _computerService.GetAvailableAsync(startUtc, endUtc, ct);
        return Ok(computers);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ComputerDto>> Create(CreateComputerRequest request, CancellationToken ct)
    {
        var created = await _computerService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id}, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ComputerDto>> UpdateStatus(
        Guid id,
        UpdateComputerStatusRequest request,
        CancellationToken ct)
    {
        var updated = await _computerService.UpdateStatusAsync(id, request.IsActive, ct);
        return Ok(updated);
    }
}