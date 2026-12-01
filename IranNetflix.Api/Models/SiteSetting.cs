using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class SiteSetting
{
    public int Id { get; set; }

    public string LogoUrl { get; set; } = string.Empty;

    [MaxLength(40)]
    public string LogoPrimaryText { get; set; } = "IRAN";

    [MaxLength(40)]
    public string LogoSecondaryText { get; set; } = "NETFLIX";

    [Range(22, 60)]
    public int LogoHeight { get; set; } = 34;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
