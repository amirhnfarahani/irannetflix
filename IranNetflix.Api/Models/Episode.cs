using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class Episode
{
    public int Id { get; set; }

    public int SeasonId { get; set; }
    public Season Season { get; set; } = null!;

    public int Number { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int? Duration { get; set; }
    public string? Synopsis { get; set; }
    public string? VideoUrl { get; set; }

    public ICollection<DownloadLink> DownloadLinks { get; set; } = new List<DownloadLink>();
}
