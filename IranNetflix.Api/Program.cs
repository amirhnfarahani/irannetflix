using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using IranNetflix.Api.Data;
using IranNetflix.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. ASP.NET Core MVC + Web API Controllers
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

// 2. Entity Framework Core (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. JWT Authentication & Role Authorization
builder.Services.AddScoped<JwtService>();
var jwtKey = builder.Configuration["Jwt:Key"]!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// 4. CORS برای اتصال بدون خطا از فرانت‌اند Nuxt/Vue (پورت 3000)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000", "http://127.0.0.1:3000" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("IranNetflixFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// 5. ایجاد/آپدیت خودکار دیتابیس و تزریق داده‌های اولیه در محیط توسعه
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if ((await db.Database.GetPendingMigrationsAsync()).Any())
    {
        await db.Database.MigrateAsync();
    }
    else
    {
        await db.Database.EnsureCreatedAsync();
    }
    //await DbSeeder.SeedAsync(db, app.Environment.ContentRootPath);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // مستندات تعاملی API در آدرس /scalar/v1

    // 6. اجرای خودکار فرانت‌اند Nuxt هم‌زمان با F5 در Visual Studio
    Process? nuxtProcess = null;
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var frontendDir = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, ".."));
        if (!File.Exists(Path.Combine(frontendDir, "package.json"))) return;

        try
        {
            using var tcp = new TcpClient();
            if (tcp.ConnectAsync("127.0.0.1", 3000).Wait(300)) return;
        }
        catch { }

        nuxtProcess = Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = "/c npm run dev",
            WorkingDirectory = frontendDir,
            UseShellExecute = false
        });

        _ = Task.Delay(5000).ContinueWith(_ =>
        {
            try
            {
                Process.Start(new ProcessStartInfo("http://localhost:3000") { UseShellExecute = true });
            }
            catch { }
        });
    });

    app.Lifetime.ApplicationStopping.Register(() =>
    {
        try
        {
            if (nuxtProcess is { HasExited: false })
                nuxtProcess.Kill(entireProcessTree: true);
        }
        catch { }
    });
}

app.UseStaticFiles();
app.UseCors("IranNetflixFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapDefaultControllerRoute();

app.Run();
