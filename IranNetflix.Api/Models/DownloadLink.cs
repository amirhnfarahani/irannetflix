using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class DownloadLink
{
    public int Id { get; set; }

    public int? MovieId { get; set; }
    public Movie? Movie { get; set; }

    public int? EpisodeId { get; set; }
    public Episode? Episode { get; set; }

    [Required, MaxLength(20)]
    public string Quality { get; set; } = "720"; // 360 | 480 | 720 | 1080 | 2160

    [Required, MaxLength(1000)]
    public string Url { get; set; } = string.Empty;

    public int? SizeMB { get; set; }

    [MaxLength(100)]
    public string? Label { get; set; } // دوبله فارسی / زیرنویس چسبیده
}
