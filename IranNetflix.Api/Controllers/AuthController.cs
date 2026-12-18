using System.Security.Claims;
using IranNetflix.Api.Data;
using IranNetflix.Api.DTOs;
using IranNetflix.Api.Models;
using IranNetflix.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return BadRequest(new { message = "این ایمیل قبلاً ثبت‌نام کرده است." });

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Avatar = dto.Avatar?.Trim() ?? string.Empty,
            Role = "user",
            Plan = dto.Plan == "premium" ? "premium" : "free",
            Status = "active",
            CreatedAt = DateTime.UtcNow,
            LastLogin = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Ok(new { token, user = MapUser(user) });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Users
            .Include(u => u.Watchlist)
            .Include(u => u.WatchHistory)
            .Include(u => u.Downloads)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { message = "ایمیل یا رمز عبور اشتباه است." });

        if (user.Status == "banned")
            return StatusCode(403, new { message = "حساب کاربری شما مسدود شده است." });

        user.LastLogin = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Ok(new { token, user = MapUser(user) });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.Users
            .Include(u => u.Watchlist)
            .Include(u => u.WatchHistory)
            .Include(u => u.Downloads)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return NotFound();
        if (user.Status == "banned")
            return StatusCode(403, new { message = "حساب کاربری شما مسدود شده است." });

        return Ok(MapUser(user));
    }

    public static object MapUser(User u) => new
    {
        id = u.Id,
        name = u.Name,
        email = u.Email,
        avatar = u.Avatar,
        plan = u.Plan,
        role = u.Role,
        status = u.Status,
        createdAt = u.CreatedAt,
        lastLogin = u.LastLogin,
        watchlist = u.Watchlist.Select(w => w.MovieId).ToList(),
        watchHistory = u.WatchHistory.OrderByDescending(h => h.WatchedAt)
            .Select(h => new { id = h.MovieId, watchedAt = h.WatchedAt, progress = h.Progress }).ToList(),
        downloads = u.Downloads.OrderByDescending(d => d.DownloadedAt)
            .Select(d => new { id = d.MovieId, quality = d.Quality, at = d.DownloadedAt }).ToList()
    };
}
