using System.ComponentModel.DataAnnotations;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VehicleTracker.Api.Auth;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Data;

namespace VehicleTracker.Api.Controllers;

public record GoogleSignInRequest([Required] string Credential);

public record UserDto(Guid Id, string Email, string Name, string? PictureUrl);

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);

public record AuthConfigDto(string GoogleClientId);

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    TokenService tokens,
    ICurrentUser currentUser,
    IOptions<GoogleAuthOptions> google,
    IOptions<JwtOptions> jwt,
    TimeProvider clock,
    ILogger<AuthController> logger) : ControllerBase
{
    private const string RefreshCookie = "vt_refresh";

    /// <summary>Public settings the sign-in page needs, so the Google Client ID lives only in appsettings.json.</summary>
    [HttpGet("config")]
    [AllowAnonymous]
    public ActionResult<AuthConfigDto> Config() => new AuthConfigDto(google.Value.ClientId);

    /// <summary>Exchanges a Google ID token (from Google Identity Services) for our own session.</summary>
    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> SignInWithGoogle(GoogleSignInRequest request, CancellationToken ct)
    {
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                request.Credential,
                new GoogleJsonWebSignature.ValidationSettings { Audience = [google.Value.ClientId] });
        }
        catch (InvalidJwtException ex)
        {
            logger.LogWarning(ex, "Rejected Google sign-in token");
            return Unauthorized(new ProblemDetails { Title = "Google sign-in could not be verified." });
        }

        if (!payload.EmailVerified)
        {
            return Unauthorized(new ProblemDetails { Title = "Your Google email address is not verified." });
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var user = await db.Users.SingleOrDefaultAsync(u => u.GoogleSubjectId == payload.Subject, ct);
        if (user is null)
        {
            user = new User { Id = Guid.NewGuid(), GoogleSubjectId = payload.Subject, CreatedAt = now };
            db.Users.Add(user);
        }

        user.Email = payload.Email;
        user.Name = string.IsNullOrWhiteSpace(payload.Name) ? payload.Email : payload.Name;
        user.PictureUrl = payload.Picture;
        user.LastLoginAt = now;

        return await IssueSessionAsync(user, ct);
    }

    /// <summary>Uses the refresh cookie to get a new access token (called on page load and when a token expires).</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken ct)
    {
        if (!Request.Cookies.TryGetValue(RefreshCookie, out var raw) || string.IsNullOrEmpty(raw))
        {
            return Unauthorized();
        }

        var hash = TokenService.Hash(raw);
        var stored = await db.RefreshTokens.Include(t => t.User).SingleOrDefaultAsync(t => t.TokenHash == hash, ct);
        var now = clock.GetUtcNow().UtcDateTime;

        if (stored is null || !stored.IsActive(now))
        {
            Response.Cookies.Delete(RefreshCookie, RefreshCookieOptions(DateTimeOffset.UnixEpoch));
            return Unauthorized();
        }

        // Rotate: each refresh token can be used once.
        stored.RevokedAt = now;
        return await IssueSessionAsync(stored.User, ct);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        if (Request.Cookies.TryGetValue(RefreshCookie, out var raw) && !string.IsNullOrEmpty(raw))
        {
            var hash = TokenService.Hash(raw);
            var stored = await db.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == hash, ct);
            if (stored is not null && stored.RevokedAt is null)
            {
                stored.RevokedAt = clock.GetUtcNow().UtcDateTime;
                await db.SaveChangesAsync(ct);
            }
        }

        Response.Cookies.Delete(RefreshCookie, RefreshCookieOptions(DateTimeOffset.UnixEpoch));
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == currentUser.Id, ct);
        if (user is null)
        {
            return Unauthorized();
        }

        return ToDto(user);
    }

    private async Task<ActionResult<AuthResponse>> IssueSessionAsync(User user, CancellationToken ct)
    {
        var (raw, refresh) = tokens.CreateRefreshToken(user.Id);
        db.RefreshTokens.Add(refresh);
        await db.SaveChangesAsync(ct);

        Response.Cookies.Append(RefreshCookie, raw, RefreshCookieOptions(refresh.ExpiresAt));

        var (access, expires) = tokens.CreateAccessToken(user);
        return new AuthResponse(access, expires, ToDto(user));
    }

    private static CookieOptions RefreshCookieOptions(DateTimeOffset expires) => new()
    {
        HttpOnly = true,
        Secure = true,           // browsers accept Secure cookies on http://localhost
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth",
        Expires = expires,
    };

    private static UserDto ToDto(User u) => new(u.Id, u.Email, u.Name, u.PictureUrl);
}
