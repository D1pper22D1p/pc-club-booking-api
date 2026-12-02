using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcClubBooking.Application.Bookings;

namespace PcClubBooking.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService) => _bookingService = bookingService;

    [HttpGet("my")]
    public async Task<ActionResult<List<BookingDto>>> GetMyBookings(CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var booking = await _bookingService.GetUserBookingsAsync(userId, ct);
        return Ok(booking);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var booking = await _bookingService.CreateBookingAsync(userId, request, ct);
        return Ok(booking);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<BookingDto>> Cancel(Guid id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var booking = await _bookingService.CancelBookingAsync(userId, id, ct);
        return Ok(booking);
    }

    private Guid GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(idClaim!);
    }
}