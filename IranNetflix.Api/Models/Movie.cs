using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class Movie
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string TitleFa { get; set; } = string.Empty;

    [MaxLength(200)]
    public string TitleEn { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int Year { get; set; }

    [Range(1, 1000)]
    public int Duration { get; set; }

    [Range(0, 10)]
    public double Imdb { get; set; }

    public string Poster { get; set; } = string.Empty;
    public string Backdrop { get; set; } = string.Empty;

    // ذخیره لیست‌ها به صورت JSON تمیز در SQL Server
    public string GenresJson { get; set; } = "[]";
    public string CastJson { get; set; } = "[]";
    public string CategoriesJson { get; set; } = "[]";

    [MaxLength(150)]
    public string Director { get; set; } = string.Empty;

    public string SynopsisFa { get; set; } = string.Empty;
    public string TrailerUrl { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }

    [Required, MaxLength(20)]
    public string Type { get; set; } = "movie"; // movie | series

    public int? SeasonsCount { get; set; }
    public int? EpisodesCount { get; set; }

    [MaxLength(80)]
    public string Country { get; set; } = "ایران";

    [MaxLength(80)]
    public string Language { get; set; } = "فارسی";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DownloadLink> DownloadLinks { get; set; } = new List<DownloadLink>();
    public ICollection<Subtitle> Subtitles { get; set; } = new List<Subtitle>();
    public ICollection<Season> Seasons { get; set; } = new List<Season>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
