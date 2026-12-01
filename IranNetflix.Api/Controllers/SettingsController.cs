using IranNetflix.Api.Data;
using IranNetflix.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SettingsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings()
    {
        var setting = await _db.SiteSettings.FirstOrDefaultAsync();
        if (setting == null)
        {
            return Ok(new
            {
                logoUrl = "",
                logoPrimaryText = "IRAN",
                logoSecondaryText = "NETFLIX",
                logoHeight = 34
            });
        }

        return Ok(new
        {
            logoUrl = setting.LogoUrl,
            logoPrimaryText = setting.LogoPrimaryText,
            logoSecondaryText = setting.LogoSecondaryText,
            logoHeight = setting.LogoHeight
        });
    }

    [Authorize(Roles = "admin")]
    [HttpPut]
    public async Task<IActionResult> UpdateSettings([FromBody] SiteSetting dto)
    {
        var setting = await _db.SiteSettings.FirstOrDefaultAsync();
        if (setting == null)
        {
            setting = new SiteSetting();
            _db.SiteSettings.Add(setting);
        }

        setting.LogoUrl = dto.LogoUrl ?? string.Empty;
        setting.LogoPrimaryText = string.IsNullOrWhiteSpace(dto.LogoPrimaryText) ? "IRAN" : dto.LogoPrimaryText.Trim();
        setting.LogoSecondaryText = string.IsNullOrWhiteSpace(dto.LogoSecondaryText) ? "NETFLIX" : dto.LogoSecondaryText.Trim();
        setting.LogoHeight = Math.Clamp(dto.LogoHeight, 22, 60);
        setting.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new
        {
            logoUrl = setting.LogoUrl,
            logoPrimaryText = setting.LogoPrimaryText,
            logoSecondaryText = setting.LogoSecondaryText,
            logoHeight = setting.LogoHeight
        });
    }
}
