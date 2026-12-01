using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcClubBooking.Application.Users;

namespace PcClubBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;

    public AuthController(UserService userService) => _userService = userService;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        var responce = await _userService.RegisterAsync(request, ct);
        return Ok(responce);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var response = await _userService.LoginAsync(request, ct);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMe(CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var profile = await _userService.GetProfileAsync(userId, ct);
        return Ok(profile);
    }

    [Authorize]
    [HttpPost("top-up")]
    public async Task<ActionResult<UserProfileDto>> TopUp(TopUpBalanceRequest request, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var profile = await _userService.TopUpBalanceAsync(userId, request.Amount, ct);
        return Ok(profile);
    }

    private Guid GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(idClaim!);
    }
}