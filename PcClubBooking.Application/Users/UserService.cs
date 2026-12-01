using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PcClubBooking.Application.Interfaces;
using PcClubBooking.Domain.Entities;
using PcClubBooking.Domain.Exceptions;

namespace PcClubBooking.Application.Users;

public class UserService
{
    private readonly IAppDbContext _context;
    private readonly IConfiguration _configuration;

    public UserService(IAppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var emailNormalized = request.Email.Trim().ToLowerInvariant();

        var exists = await _context.Users.AnyAsync(u => u.Email == emailNormalized, ct);
        if (exists)
            throw new BusinessRuleException("Пользователь с таким Email уже зарегистрирован.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = emailNormalized,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Balance = 0m,
            Role = request.Role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        var token = GenerateJwtToken(user);
        return new AuthResponse(token, user.Id, user.Email, user.Role, user.Balance);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var emailNormalized = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == emailNormalized, ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new BusinessRuleException("Неверный Email или пароль.");

        var token = GenerateJwtToken(user);
        return new AuthResponse(token, user.Id, user.Email, user.Role, user.Balance);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new BusinessRuleException("Пользователь не найден.");

        return new UserProfileDto(user.Id, user.Email, user.Role, user.Balance);
    }

    public async Task<UserProfileDto> TopUpBalanceAsync(Guid userId, decimal amount, CancellationToken ct = default)
    {
        if (amount <= 0)
            throw new BusinessRuleException("Сумма пополнения должна быть больше нуля.");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new BusinessRuleException("Пользователь не найден");

        user.Balance += amount;
        await _context.SaveChangesAsync(ct);

        return new UserProfileDto(user.Id, user.Email, user.Role, user.Balance);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
          new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
          new Claim(ClaimTypes.Email, user.Email),
          new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpirationMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}