using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class UserWatchlist
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

public class WatchHistoryItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    [Range(0, 100)]
    public int Progress { get; set; }

    public DateTime WatchedAt { get; set; } = DateTime.UtcNow;
}

public class DownloadHistoryItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    [Required, MaxLength(60)]
    public string Quality { get; set; } = "720p";

    public DateTime DownloadedAt { get; set; } = DateTime.UtcNow;
}
