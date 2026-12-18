using System.ComponentModel.DataAnnotations;

namespace IranNetflix.Api.DTOs;

public class RegisterDto
{
    [Required, MinLength(2), MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    public string? Plan { get; set; } = "free";
    public string? Avatar { get; set; }
}

public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class UpdateProfileDto
{
    [MaxLength(120)]
    public string? Name { get; set; }

    [EmailAddress, MaxLength(180)]
    public string? Email { get; set; }

    public string? Avatar { get; set; }
}

public class ChangePasswordDto
{
    [Required]
    public string OldPassword { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}

public class UpdateSubscriptionDto
{
    [Required]
    public string Plan { get; set; } = "free";
}

public class AdminUpdateUserDto
{
    [MaxLength(120)]
    public string? Name { get; set; }

    public string? Role { get; set; }
    public string? Plan { get; set; }
    public string? Status { get; set; }
}

public class CreateCommentDto
{
    [Range(1, 10)]
    public int Rating { get; set; } = 9;

    [Required, MinLength(3), MaxLength(2000)]
    public string Text { get; set; } = string.Empty;
}

public class AdminReplyDto
{
    public string? AdminName { get; set; }

    [Required, MinLength(2), MaxLength(2000)]
    public string Text { get; set; } = string.Empty;
}

public class CommentResponseDto
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int UserId { get; set; }
    public string User { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public int Rating { get; set; }
    public string Date { get; set; } = string.Empty;
    public string? EditedAt { get; set; }
    public string Text { get; set; } = string.Empty;
    public AdminReplyResponseDto? AdminReply { get; set; }
}

public class AdminReplyResponseDto
{
    public string AdminName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}
