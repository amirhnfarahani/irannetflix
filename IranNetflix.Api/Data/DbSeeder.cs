using System.Text.Json;
using IranNetflix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, string contentRootPath)
    {
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User
                {
                    Name = "مدیر سایت",
                    Email = "admin@irannetflix.ir",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin1234"),
                    Role = "admin",
                    Plan = "premium",
                    Status = "active",
                    CreatedAt = DateTime.UtcNow.AddDays(-60)
                },
                new User
                {
                    Name = "علی رضایی",
                    Email = "user@irannetflix.ir",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("user1234"),
                    Role = "user",
                    Plan = "free",
                    Status = "active",
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Movies.AnyAsync())
        {
            // خواندن دیتای اولیه از فایل data/movies.json پروژه فرانت‌اند در صورت وجود
            var jsonPath = Path.GetFullPath(Path.Combine(contentRootPath, "..", "data", "movies.json"));
            if (File.Exists(jsonPath))
            {
                var raw = await File.ReadAllTextAsync(jsonPath);
                using var doc = JsonDocument.Parse(raw);
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    var movie = new Movie
                    {
                        TitleFa = el.TryGetProperty("title_fa", out var tf) ? tf.GetString() ?? "" : "",
                        TitleEn = el.TryGetProperty("title_en", out var te) ? te.GetString() ?? "" : "",
                        Year = el.TryGetProperty("year", out var yr) ? yr.GetInt32() : 2024,
                        Duration = el.TryGetProperty("duration", out var dur) ? dur.GetInt32() : 100,
                        Imdb = el.TryGetProperty("imdb", out var im) ? im.GetDouble() : 7.5,
                        Poster = el.TryGetProperty("poster", out var ps) ? ps.GetString() ?? "" : "",
                        Backdrop = el.TryGetProperty("backdrop", out var bd) ? bd.GetString() ?? "" : "",
                        GenresJson = el.TryGetProperty("genre", out var gr) ? gr.GetRawText() : "[]",
                        CastJson = el.TryGetProperty("cast", out var cs) ? cs.GetRawText() : "[]",
                        CategoriesJson = el.TryGetProperty("category", out var ct) ? ct.GetRawText() : "[]",
                        Director = el.TryGetProperty("director", out var dr) ? dr.GetString() ?? "" : "",
                        SynopsisFa = el.TryGetProperty("synopsis_fa", out var sy) ? sy.GetString() ?? "" : "",
                        TrailerUrl = el.TryGetProperty("trailer_url", out var tr) ? tr.GetString() ?? "" : "",
                        Type = el.TryGetProperty("type", out var tp) ? tp.GetString() ?? "movie" : "movie",
                        SeasonsCount = el.TryGetProperty("seasons", out var sn) && sn.ValueKind == JsonValueKind.Number ? sn.GetInt32() : null,
                        EpisodesCount = el.TryGetProperty("episodes", out var ep) && ep.ValueKind == JsonValueKind.Number ? ep.GetInt32() : null,
                        Country = el.TryGetProperty("country", out var co) ? co.GetString() ?? "ایران" : "ایران",
                        Language = el.TryGetProperty("language", out var ln) ? ln.GetString() ?? "فارسی" : "فارسی"
                    };

                    if (movie.Type == "series" && (movie.SeasonsCount ?? 0) > 0)
                    {
                        var sCount = movie.SeasonsCount!.Value;
                        var totalEps = movie.EpisodesCount ?? (sCount * 6);
                        var perSeason = Math.Max(1, totalEps / sCount);
                        for (int s = 1; s <= sCount; s++)
                        {
                            var season = new Season { SeasonNumber = s, Title = $"فصل {s}" };
                            for (int e = 1; e <= perSeason; e++)
                            {
                                season.Episodes.Add(new Episode
                                {
                                    Number = e,
                                    Title = $"قسمت {e}",
                                    Duration = movie.Duration > 0 ? movie.Duration : 50
                                });
                            }
                            movie.Seasons.Add(season);
                        }
                    }

                    db.Movies.Add(movie);
                }
                await db.SaveChangesAsync();
            }
        }
    }
}
