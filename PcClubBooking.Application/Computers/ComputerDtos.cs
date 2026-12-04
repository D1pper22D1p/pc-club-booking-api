using PcClubBooking.Domain.Enums;

namespace PcClubBooking.Application.Computers;

public record ComputerDto(
    Guid Id,
    int Number,
    ComputerZone Zone,
    string Specs,
    decimal HourlyRate,
    bool IsActive
);

public record CreateComputerRequest(
    int Number,
    ComputerZone Zone,
    string Specs,
    decimal HourlyRate
);

public record UpdateComputerStatusRequest(bool IsActive);