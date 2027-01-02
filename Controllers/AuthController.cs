using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;
using VeterinaryClinicManagementSystem.Security;
using VeterinaryClinicManagementSystem.Services;

namespace VeterinaryClinicManagementSystem.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthUserDto>> Login(
        ApiLoginRequest request,
        CancellationToken ct)
    {
        var identifier = !string.IsNullOrWhiteSpace(request.Username)
            ? request.Username
            : request.Email;

        if (string.IsNullOrWhiteSpace(identifier))
        {
            return BadRequest(new { message = "username or email is required." });
        }

        var user = await _authService.ValidateCredentialsAsync(
            identifier,
            request.Password,
            ct);

        if (user is null)
        {
            return Unauthorized(new { message = "Invalid username/email or password." });
        }

        var principal = AuthClaims.Create(user);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = request.RememberMe
        };

        if (request.RememberMe)
        {
            authProperties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7);
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        return Ok(ToDto(user));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<AuthUserDto> Me()
    {
        var userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var username = User.Identity?.Name ?? string.Empty;
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var permissions = User.FindAll(AppClaimTypes.Permission)
            .Select(c => c.Value)
            .OrderBy(p => p)
            .ToList();

        return Ok(new AuthUserDto(userId, username, email, role, permissions));
    }

    private static AuthUserDto ToDto(User user)
        => new(
            user.UserId,
            user.Username,
            user.Email,
            user.Role.RoleName,
            user.Role.RolePermissions
                .Select(rp => rp.Permission.PermissionName)
                .OrderBy(p => p)
                .ToList());
}
