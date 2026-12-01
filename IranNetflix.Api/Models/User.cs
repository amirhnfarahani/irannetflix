using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string Avatar { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Plan { get; set; } = "free"; // free | premium

    [Required, MaxLength(20)]
    public string Role { get; set; } = "user"; // user | admin

    [Required, MaxLength(20)]
    public string Status { get; set; } = "active"; // active | banned

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }

    public ICollection<UserWatchlist> Watchlist { get; set; } = new List<UserWatchlist>();
    public ICollection<WatchHistoryItem> WatchHistory { get; set; } = new List<WatchHistoryItem>();
    public ICollection<DownloadHistoryItem> Downloads { get; set; } = new List<DownloadHistoryItem>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
