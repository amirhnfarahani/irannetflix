using System.Security.Claims;
using IranNetflix.Api.Data;
using IranNetflix.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Controllers;

[Authorize(Roles = "admin")]
[ApiController]
[Route("api/admin/users")]
public class AdminUsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminUsersController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _db.Users
            .Include(u => u.Watchlist)
            .Include(u => u.WatchHistory)
            .Include(u => u.Downloads)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return Ok(users.Select(AuthController.MapUser));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] AdminUpdateUserDto dto)
    {
        var user = await _db.Users
            .Include(u => u.Watchlist)
            .Include(u => u.WatchHistory)
            .Include(u => u.Downloads)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound(new { message = "کاربر پیدا نشد." });

        if (id == CurrentUserId && (dto.Role == "user" || dto.Status == "banned"))
            return BadRequest(new { message = "نمی‌توانید دسترسی یا وضعیت حساب خودتان را کاهش دهید." });

        if (dto.Role == "user" && user.Role == "admin")
        {
            var adminCount = await _db.Users.CountAsync(u => u.Role == "admin");
            if (adminCount <= 1)
                return BadRequest(new { message = "حداقل یک مدیر باید باقی بماند." });
        }

        if (!string.IsNullOrWhiteSpace(dto.Name)) user.Name = dto.Name.Trim();
        if (dto.Role is "admin" or "user") user.Role = dto.Role;
        if (dto.Plan is "free" or "premium") user.Plan = dto.Plan;
        if (dto.Status is "active" or "banned") user.Status = dto.Status;

        await _db.SaveChangesAsync();
        return Ok(AuthController.MapUser(user));
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "کاربر پیدا نشد." });
        if (id == CurrentUserId && status == "banned")
            return BadRequest(new { message = "نمی‌توانید حساب خودتان را مسدود کنید." });

        user.Status = status == "banned" ? "banned" : "active";
        await _db.SaveChangesAsync();
        return Ok(new { user.Id, user.Status });
    }

    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromQuery] string role)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "کاربر پیدا نشد." });
        if (id == CurrentUserId && role == "user")
            return BadRequest(new { message = "نمی‌توانید دسترسی حساب خودتان را کاهش دهید." });

        if (role == "user" && user.Role == "admin" && await _db.Users.CountAsync(u => u.Role == "admin") <= 1)
            return BadRequest(new { message = "حداقل یک مدیر باید باقی بماند." });

        user.Role = role == "admin" ? "admin" : "user";
        await _db.SaveChangesAsync();
        return Ok(new { user.Id, user.Role });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (id == CurrentUserId)
            return BadRequest(new { message = "نمی‌توانید حساب خودتان را حذف کنید." });

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound(new { message = "کاربر پیدا نشد." });

        if (user.Role == "admin" && await _db.Users.CountAsync(u => u.Role == "admin") <= 1)
            return BadRequest(new { message = "حداقل یک مدیر باید باقی بماند." });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
