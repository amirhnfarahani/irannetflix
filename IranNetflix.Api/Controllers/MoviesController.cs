using System.Text.Json;
using IranNetflix.Api.Data;
using IranNetflix.Api.DTOs;
using IranNetflix.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MoviesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovies(
        string? search,
        string? type,
        int? yearFrom,
        int? yearTo,
        double? minImdb,
        string? language,
        int page = 1,
        int pageSize = 100)
    {
        var query = _db.Movies
            .Include(m => m.DownloadLinks)
            .Include(m => m.Subtitles)
            .Include(m => m.Seasons).ThenInclude(s => s.Episodes).ThenInclude(e => e.DownloadLinks)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(m =>
                m.TitleFa.Contains(q) ||
                m.TitleEn.Contains(q) ||
                m.Director.Contains(q) ||
                m.GenresJson.Contains(q) ||
                m.CastJson.Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(type) && type != "all")
            query = query.Where(m => m.Type == type);

        if (yearFrom.HasValue) query = query.Where(m => m.Year >= yearFrom.Value);
        if (yearTo.HasValue) query = query.Where(m => m.Year <= yearTo.Value);
        if (minImdb.HasValue) query = query.Where(m => m.Imdb >= minImdb.Value);
        if (!string.IsNullOrWhiteSpace(language)) query = query.Where(m => m.Language == language);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            movies = items.Select(ToDto).ToList()
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMovieById(int id)
    {
        var movie = await _db.Movies
            .Include(m => m.DownloadLinks)
            .Include(m => m.Subtitles)
            .Include(m => m.Seasons).ThenInclude(s => s.Episodes).ThenInclude(e => e.DownloadLinks)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound(new { message = "فیلم مورد نظر یافت نشد." });
        return Ok(ToDto(movie));
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] MovieDto dto)
    {
        var movie = FromDto(dto);
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, ToDto(movie));
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMovie(int id, [FromBody] MovieDto dto)
    {
        var movie = await _db.Movies
            .Include(m => m.DownloadLinks)
            .Include(m => m.Subtitles)
            .Include(m => m.Seasons).ThenInclude(s => s.Episodes).ThenInclude(e => e.DownloadLinks)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound(new { message = "فیلم مورد نظر یافت نشد." });

        movie.TitleFa = dto.TitleFa.Trim();
        movie.TitleEn = dto.TitleEn.Trim();
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.Imdb = dto.Imdb;
        movie.Poster = dto.Poster;
        movie.Backdrop = dto.Backdrop;
        movie.GenresJson = JsonSerializer.Serialize(dto.Genre ?? new());
        movie.Director = dto.Director;
        movie.CastJson = JsonSerializer.Serialize(dto.Cast ?? new());
        movie.SynopsisFa = dto.SynopsisFa;
        movie.CategoriesJson = JsonSerializer.Serialize(dto.Category ?? new());
        movie.TrailerUrl = dto.TrailerUrl;
        movie.VideoUrl = dto.VideoUrl;
        movie.Type = dto.Type;
        movie.SeasonsCount = dto.Seasons;
        movie.EpisodesCount = dto.Episodes;
        movie.Country = dto.Country;
        movie.Language = dto.Language;

        _db.DownloadLinks.RemoveRange(movie.DownloadLinks);
        if (dto.DownloadLinks != null)
        {
            foreach (var dl in dto.DownloadLinks)
                movie.DownloadLinks.Add(new DownloadLink { Quality = dl.Quality, Url = dl.Url, SizeMB = dl.SizeMB, Label = dl.Label });
        }

        _db.Subtitles.RemoveRange(movie.Subtitles);
        if (dto.Subtitles != null)
        {
            foreach (var sub in dto.Subtitles)
                movie.Subtitles.Add(new Subtitle { Label = sub.Label, SrcLang = sub.Srclang, Src = sub.Src, IsDefault = sub.Default });
        }

        if (dto.SeasonList != null)
        {
            foreach (var oldSeason in movie.Seasons)
            {
                foreach (var oldEp in oldSeason.Episodes)
                {
                    _db.DownloadLinks.RemoveRange(oldEp.DownloadLinks);
                }
                _db.Episodes.RemoveRange(oldSeason.Episodes);
            }
            _db.Seasons.RemoveRange(movie.Seasons);

            foreach (var s in dto.SeasonList)
            {
                var season = new Season { SeasonNumber = s.SeasonNumber, Title = s.Title };
                foreach (var ep in s.Episodes)
                {
                    var episode = new Episode
                    {
                        Number = ep.Number,
                        Title = ep.Title,
                        Duration = ep.Duration,
                        Synopsis = ep.Synopsis,
                        VideoUrl = ep.VideoUrl
                    };
                    if (ep.DownloadLinks != null)
                    {
                        foreach (var edl in ep.DownloadLinks)
                            episode.DownloadLinks.Add(new DownloadLink { Quality = edl.Quality, Url = edl.Url, SizeMB = edl.SizeMB, Label = edl.Label });
                    }
                    season.Episodes.Add(episode);
                }
                movie.Seasons.Add(season);
            }
        }

        await _db.SaveChangesAsync();
        return Ok(ToDto(movie));
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound(new { message = "فیلم مورد نظر یافت نشد." });

        // حذف لینک‌های دانلودِ قسمت‌های سریال و رکوردهای وابسته پیش از حذف فیلم برای جلوگیری از خطای کلید خارجی در SQL Server
        var episodeIds = await _db.Episodes
            .Where(e => e.Season.MovieId == id)
            .Select(e => e.Id)
            .ToListAsync();

        if (episodeIds.Count > 0)
            await _db.DownloadLinks.Where(d => d.EpisodeId != null && episodeIds.Contains(d.EpisodeId.Value)).ExecuteDeleteAsync();

        await _db.UserWatchlists.Where(w => w.MovieId == id).ExecuteDeleteAsync();
        await _db.WatchHistories.Where(h => h.MovieId == id).ExecuteDeleteAsync();
        await _db.DownloadHistories.Where(d => d.MovieId == id).ExecuteDeleteAsync();

        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();
        return NoContent();
    }
    [Authorize(Roles = "admin")]
    [HttpDelete("all")]
    public async Task<IActionResult> DeleteAllMovies()
    {
        await _db.DownloadLinks.ExecuteDeleteAsync();
        await _db.Subtitles.ExecuteDeleteAsync();
        await _db.Episodes.ExecuteDeleteAsync();
        await _db.Seasons.ExecuteDeleteAsync();
        await _db.Comments.ExecuteDeleteAsync();
        await _db.UserWatchlists.ExecuteDeleteAsync();
        await _db.WatchHistories.ExecuteDeleteAsync();
        await _db.DownloadHistories.ExecuteDeleteAsync();
        var deletedCount = await _db.Movies.ExecuteDeleteAsync();

        return Ok(new { deletedCount, message = "همه‌ی فیلم‌ها و سریال‌ها حذف شدند." });
    }

    private static Movie FromDto(MovieDto dto)
    {
        var movie = new Movie
        {
            TitleFa = dto.TitleFa.Trim(),
            TitleEn = dto.TitleEn.Trim(),
            Year = dto.Year,
            Duration = dto.Duration,
            Imdb = dto.Imdb,
            Poster = dto.Poster,
            Backdrop = dto.Backdrop,
            GenresJson = JsonSerializer.Serialize(dto.Genre ?? new()),
            Director = dto.Director,
            CastJson = JsonSerializer.Serialize(dto.Cast ?? new()),
            SynopsisFa = dto.SynopsisFa,
            CategoriesJson = JsonSerializer.Serialize(dto.Category ?? new()),
            TrailerUrl = dto.TrailerUrl,
            VideoUrl = dto.VideoUrl,
            Type = dto.Type,
            SeasonsCount = dto.Seasons,
            EpisodesCount = dto.Episodes,
            Country = dto.Country,
            Language = dto.Language
        };

        if (dto.DownloadLinks != null)
        {
            foreach (var dl in dto.DownloadLinks)
                movie.DownloadLinks.Add(new DownloadLink { Quality = dl.Quality, Url = dl.Url, SizeMB = dl.SizeMB, Label = dl.Label });
        }

        if (dto.Subtitles != null)
        {
            foreach (var sub in dto.Subtitles)
                movie.Subtitles.Add(new Subtitle { Label = sub.Label, SrcLang = sub.Srclang, Src = sub.Src, IsDefault = sub.Default });
        }

        if (dto.SeasonList != null)
        {
            foreach (var s in dto.SeasonList)
            {
                var season = new Season { SeasonNumber = s.SeasonNumber, Title = s.Title };
                foreach (var ep in s.Episodes)
                {
                    var episode = new Episode
                    {
                        Number = ep.Number,
                        Title = ep.Title,
                        Duration = ep.Duration,
                        Synopsis = ep.Synopsis,
                        VideoUrl = ep.VideoUrl
                    };
                    if (ep.DownloadLinks != null)
                    {
                        foreach (var edl in ep.DownloadLinks)
                            episode.DownloadLinks.Add(new DownloadLink { Quality = edl.Quality, Url = edl.Url, SizeMB = edl.SizeMB, Label = edl.Label });
                    }
                    season.Episodes.Add(episode);
                }
                movie.Seasons.Add(season);
            }
        }

        return movie;
    }

    private static MovieDto ToDto(Movie m) => new()
    {
        Id = m.Id,
        TitleFa = m.TitleFa,
        TitleEn = m.TitleEn,
        Year = m.Year,
        Duration = m.Duration,
        Imdb = m.Imdb,
        Poster = m.Poster,
        Backdrop = m.Backdrop,
        Genre = JsonSerializer.Deserialize<List<string>>(m.GenresJson) ?? new(),
        Director = m.Director,
        Cast = JsonSerializer.Deserialize<List<string>>(m.CastJson) ?? new(),
        SynopsisFa = m.SynopsisFa,
        Category = JsonSerializer.Deserialize<List<string>>(m.CategoriesJson) ?? new(),
        TrailerUrl = m.TrailerUrl,
        VideoUrl = m.VideoUrl,
        Type = m.Type,
        Seasons = m.SeasonsCount,
        Episodes = m.EpisodesCount,
        Country = m.Country,
        Language = m.Language,
        DownloadLinks = m.DownloadLinks.Any()
            ? m.DownloadLinks.Select(d => new DownloadLinkDto { Quality = d.Quality, Url = d.Url, SizeMB = d.SizeMB, Label = d.Label }).ToList()
            : null,
        Subtitles = m.Subtitles.Any()
            ? m.Subtitles.Select(s => new SubtitleDto { Label = s.Label, Srclang = s.SrcLang, Src = s.Src, Default = s.IsDefault }).ToList()
            : null,
        SeasonList = m.Seasons.Any()
            ? m.Seasons.OrderBy(s => s.SeasonNumber).Select(s => new SeasonDto
            {
                SeasonNumber = s.SeasonNumber,
                Title = s.Title,
                Episodes = s.Episodes.OrderBy(e => e.Number).Select(e => new EpisodeDto
                {
                    Number = e.Number,
                    Title = e.Title,
                    Duration = e.Duration,
                    Synopsis = e.Synopsis,
                    VideoUrl = e.VideoUrl,
                    DownloadLinks = e.DownloadLinks.Any()
                        ? e.DownloadLinks.Select(d => new DownloadLinkDto { Quality = d.Quality, Url = d.Url, SizeMB = d.SizeMB, Label = d.Label }).ToList()
                        : null
                }).ToList()
            }).ToList()
            : null
    };

}
