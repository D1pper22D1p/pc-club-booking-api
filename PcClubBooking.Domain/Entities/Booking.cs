using PcClubBooking.Domain.Enums;

namespace PcClubBooking.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; }

    //foreignKeys
    public Guid ComputerId { get; set; }
    public Guid UserId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    //navigation ops
    public User User { get; set; } = null!;
    public Computer Computer { get; set; } = null!;
}