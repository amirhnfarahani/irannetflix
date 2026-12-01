using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class Season
{
    public int Id { get; set; }

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    public int SeasonNumber { get; set; }

    [MaxLength(150)]
    public string? Title { get; set; }

    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
}
