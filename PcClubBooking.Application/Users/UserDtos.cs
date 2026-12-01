using PcClubBooking.Domain.Enums;

namespace PcClubBooking.Application.Users;

public record RegisterRequest(string Email, string Password, UserRole Role = UserRole.User);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, Guid UserId, string Email, UserRole Role, decimal Balance);
public record UserProfileDto(Guid Id, string Email, UserRole Role, decimal Balance);
public record TopUpBalanceRequest(decimal Amount);