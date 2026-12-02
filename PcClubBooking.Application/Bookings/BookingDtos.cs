using PcClubBooking.Domain.Enums;

namespace PcClubBooking.Application.Bookings;

public record CreateBookingRequest(
    Guid ComputerId,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc
);

public record BookingDto(
    Guid Id,
    Guid ComputerId,
    int ComputerNumber,
    ComputerZone Zone,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    decimal TotalPrice,
    BookingStatus Status
);