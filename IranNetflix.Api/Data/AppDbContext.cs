using IranNetflix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IranNetflix.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<DownloadLink> DownloadLinks => Set<DownloadLink>();
    public DbSet<Subtitle> Subtitles => Set<Subtitle>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<UserWatchlist> UserWatchlists => Set<UserWatchlist>();
    public DbSet<WatchHistoryItem> WatchHistories => Set<WatchHistoryItem>();
    public DbSet<DownloadHistoryItem> DownloadHistories => Set<DownloadHistoryItem>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<UserWatchlist>()
            .HasIndex(w => new { w.UserId, w.MovieId })
            .IsUnique();

        modelBuilder.Entity<WatchHistoryItem>()
            .HasIndex(h => new { h.UserId, h.MovieId })
            .IsUnique();

        modelBuilder.Entity<DownloadLink>()
            .HasOne(d => d.Movie)
            .WithMany(m => m.DownloadLinks)
            .HasForeignKey(d => d.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DownloadLink>()
            .HasOne(d => d.Episode)
            .WithMany(e => e.DownloadLinks)
            .HasForeignKey(d => d.EpisodeId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Season>()
            .HasOne(s => s.Movie)
            .WithMany(m => m.Seasons)
            .HasForeignKey(s => s.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Episode>()
            .HasOne(e => e.Season)
            .WithMany(s => s.Episodes)
            .HasForeignKey(e => e.SeasonId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Movie)
            .WithMany(m => m.Comments)
            .HasForeignKey(c => c.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
