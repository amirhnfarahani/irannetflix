using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace IranNetflix.Api.DTOs;

public class DownloadLinkDto
{
    [Required]
    public string Quality { get; set; } = "720";

    [Required]
    public string Url { get; set; } = string.Empty;

    public int? SizeMB { get; set; }
    public string? Label { get; set; }
}

public class SubtitleDto
{
    [Required]
    public string Label { get; set; } = "فارسی";

    [Required]
    public string Srclang { get; set; } = "fa";

    [Required]
    public string Src { get; set; } = string.Empty;

    public bool Default { get; set; }
}

public class EpisodeDto
{
    public int Number { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public int? Duration { get; set; }
    public string? Synopsis { get; set; }

    [JsonPropertyName("video_url")]
    public string? VideoUrl { get; set; }

    [JsonPropertyName("download_links")]
    public List<DownloadLinkDto>? DownloadLinks { get; set; }
}

public class SeasonDto
{
    public int SeasonNumber { get; set; }
    public string? Title { get; set; }
    public List<EpisodeDto> Episodes { get; set; } = new();
}

public class MovieDto
{
    public int Id { get; set; }

    [Required]
    [JsonPropertyName("title_fa")]
    public string TitleFa { get; set; } = string.Empty;

    [JsonPropertyName("title_en")]
    public string TitleEn { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int Year { get; set; }

    [Range(1, 1000)]
    public int Duration { get; set; }

    [Range(0, 10)]
    public double Imdb { get; set; }

    public string Poster { get; set; } = string.Empty;
    public string Backdrop { get; set; } = string.Empty;
    public List<string> Genre { get; set; } = new();
    public string Director { get; set; } = string.Empty;
    public List<string> Cast { get; set; } = new();

    [JsonPropertyName("synopsis_fa")]
    public string SynopsisFa { get; set; } = string.Empty;

    public List<string> Category { get; set; } = new();

    [JsonPropertyName("trailer_url")]
    public string TrailerUrl { get; set; } = string.Empty;

    [JsonPropertyName("video_url")]
    public string? VideoUrl { get; set; }

    [JsonPropertyName("download_links")]
    public List<DownloadLinkDto>? DownloadLinks { get; set; }

    public List<SubtitleDto>? Subtitles { get; set; }

    [Required]
    public string Type { get; set; } = "movie";

    public int? Seasons { get; set; }
    public int? Episodes { get; set; }

    [JsonPropertyName("season_list")]
    public List<SeasonDto>? SeasonList { get; set; }

    public string Country { get; set; } = "ایران";
    public string Language { get; set; } = "فارسی";
}
