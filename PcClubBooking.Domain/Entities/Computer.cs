using PcClubBooking.Domain.Enums;

namespace PcClubBooking.Domain.Entities;

public class Computer
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public ComputerZone Zone { get; set; }
    public string Specs { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Booking> Bookings { get; set; } = new();
}