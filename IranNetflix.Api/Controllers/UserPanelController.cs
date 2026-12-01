using System.Security.Claims;
using IranNetflix.Api.Data;
using IranNetflix.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/panel")]
public class UserPanelController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserPanelController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("watchlist/{movieId:int}")]
    public async Task<IActionResult> ToggleWatchlist(int movieId)
    {
        var existing = await _db.UserWatchlists
            .FirstOrDefaultAsync(w => w.UserId == CurrentUserId && w.MovieId == movieId);

        if (existing != null)
        {
            _db.UserWatchlists.Remove(existing);
            await _db.SaveChangesAsync();
            return Ok(new { inWatchlist = false });
        }

        _db.UserWatchlists.Add(new UserWatchlist { UserId = CurrentUserId, MovieId = movieId });
        await _db.SaveChangesAsync();
        return Ok(new { inWatchlist = true });
    }

    [HttpPost("history/{movieId:int}")]
    public async Task<IActionResult> UpsertHistory(int movieId, [FromQuery] int progress = 10)
    {
        progress = Math.Clamp(progress, 0, 100);
        var item = await _db.WatchHistories
            .FirstOrDefaultAsync(h => h.UserId == CurrentUserId && h.MovieId == movieId);

        if (item == null)
        {
            _db.WatchHistories.Add(new WatchHistoryItem { UserId = CurrentUserId, MovieId = movieId, Progress = progress });
        }
        else
        {
            item.Progress = Math.Max(item.Progress, progress);
            item.WatchedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }

    [HttpDelete("history")]
    public async Task<IActionResult> ClearHistory()
    {
        var items = _db.WatchHistories.Where(h => h.UserId == CurrentUserId);
        _db.WatchHistories.RemoveRange(items);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("downloads/{movieId:int}")]
    public async Task<IActionResult> RecordDownload(int movieId, [FromQuery] string quality = "720p")
    {
        _db.DownloadHistories.Add(new DownloadHistoryItem
        {
            UserId = CurrentUserId,
            MovieId = movieId,
            Quality = quality
        });
        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }

    [HttpDelete("downloads")]
    public async Task<IActionResult> ClearDownloads()
    {
        var items = _db.DownloadHistories.Where(d => d.UserId == CurrentUserId);
        _db.DownloadHistories.RemoveRange(items);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
