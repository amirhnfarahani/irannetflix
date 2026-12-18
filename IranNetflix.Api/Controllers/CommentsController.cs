using System.Globalization;
using System.Security.Claims;
using IranNetflix.Api.Data;
using IranNetflix.Api.DTOs;
using IranNetflix.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Controllers;

[ApiController]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CommentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("api/movies/{movieId:int}/comments")]
    public async Task<IActionResult> GetMovieComments(int movieId)
    {
        var list = await _db.Comments
            .Include(c => c.User)
            .Where(c => c.MovieId == movieId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(list.Select(ToDto));
    }

    [Authorize]
    [HttpGet("api/comments/me")]
    public async Task<IActionResult> GetMyComments()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var list = await _db.Comments
            .Include(c => c.User)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(list.Select(ToDto));
    }

    [Authorize(Roles = "admin")]
    [HttpGet("api/comments")]
    public async Task<IActionResult> GetAllComments()
    {
        var list = await _db.Comments
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(list.Select(ToDto));
    }

    [Authorize]
    [HttpPost("api/movies/{movieId:int}/comments")]
    public async Task<IActionResult> AddComment(int movieId, [FromBody] CreateCommentDto dto)
    {
        if (!await _db.Movies.AnyAsync(m => m.Id == movieId))
            return NotFound(new { message = "فیلم مورد نظر یافت نشد." });

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var comment = new Comment
        {
            MovieId = movieId,
            UserId = userId,
            Rating = dto.Rating,
            Text = dto.Text.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        comment.User = user;

        return Ok(ToDto(comment));
    }

    [Authorize]
    [HttpPut("api/movies/{movieId:int}/comments/{commentId:int}")]
    public async Task<IActionResult> UpdateComment(int movieId, int commentId, [FromBody] CreateCommentDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var comment = await _db.Comments.Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == commentId && c.MovieId == movieId);

        if (comment == null) return NotFound(new { message = "نظر یافت نشد." });
        if (comment.UserId != userId && !User.IsInRole("admin")) return Forbid();

        comment.Rating = dto.Rating;
        comment.Text = dto.Text.Trim();
        comment.EditedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToDto(comment));
    }

    [Authorize]
    [HttpDelete("api/movies/{movieId:int}/comments/{commentId:int}")]
    public async Task<IActionResult> DeleteComment(int movieId, int commentId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.MovieId == movieId);
        if (comment == null) return NotFound();
        if (comment.UserId != userId && !User.IsInRole("admin")) return Forbid();

        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPost("api/movies/{movieId:int}/comments/{commentId:int}/reply")]
    public async Task<IActionResult> ReplyToComment(int movieId, int commentId, [FromBody] AdminReplyDto dto)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.MovieId == movieId);
        if (comment == null) return NotFound(new { message = "نظر یافت نشد." });

        comment.AdminReplyName = string.IsNullOrWhiteSpace(dto.AdminName)
            ? (User.FindFirstValue(ClaimTypes.Name) ?? "مدیر سایت")
            : dto.AdminName.Trim();
        comment.AdminReplyText = dto.Text.Trim();
        comment.AdminReplyDate = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(new AdminReplyResponseDto
        {
            AdminName = comment.AdminReplyName,
            Text = comment.AdminReplyText,
            Date = FormatPersianDate(comment.AdminReplyDate.Value)
        });
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("api/movies/{movieId:int}/comments/{commentId:int}/reply")]
    public async Task<IActionResult> DeleteReply(int movieId, int commentId)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.MovieId == movieId);
        if (comment == null) return NotFound();

        comment.AdminReplyName = null;
        comment.AdminReplyText = null;
        comment.AdminReplyDate = null;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static string FormatPersianDate(DateTime dt)
    {
        var pc = new PersianCalendar();
        string[] months = { "", "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };
        return $"{pc.GetDayOfMonth(dt)} {months[pc.GetMonth(dt)]} {pc.GetYear(dt)}";
    }

    private static CommentResponseDto ToDto(Comment c) => new()
    {
        Id = c.Id,
        MovieId = c.MovieId,
        UserId = c.UserId,
        User = c.User?.Name ?? "کاربر",
        Avatar = string.IsNullOrWhiteSpace(c.User?.Avatar) ? null : c.User.Avatar,
        Rating = c.Rating,
        Date = FormatPersianDate(c.CreatedAt),
        EditedAt = c.EditedAt.HasValue ? FormatPersianDate(c.EditedAt.Value) : null,
        Text = c.Text,
        AdminReply = !string.IsNullOrWhiteSpace(c.AdminReplyText)
            ? new AdminReplyResponseDto
            {
                AdminName = c.AdminReplyName ?? "مدیر سایت",
                Text = c.AdminReplyText,
                Date = c.AdminReplyDate.HasValue ? FormatPersianDate(c.AdminReplyDate.Value) : ""
            }
            : null
    };
}
