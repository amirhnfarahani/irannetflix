using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class Subtitle
{
    public int Id { get; set; }

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    [Required, MaxLength(60)]
    public string Label { get; set; } = "فارسی";

    [Required, MaxLength(10)]
    public string SrcLang { get; set; } = "fa";

    [Required, MaxLength(1000)]
    public string Src { get; set; } = string.Empty;

    public bool IsDefault { get; set; }
}
