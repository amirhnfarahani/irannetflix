using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.Models;

public class Comment
{
    public int Id { get; set; }

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Range(1, 10)]
    public int Rating { get; set; } = 9;

    [Required, MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EditedAt { get; set; }

    // پاسخ مدیر سایت به این نظر
    [MaxLength(120)]
    public string? AdminReplyName { get; set; }

    [MaxLength(2000)]
    public string? AdminReplyText { get; set; }

    public DateTime? AdminReplyDate { get; set; }
}
