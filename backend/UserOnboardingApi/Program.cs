using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using UserOnboardingApi.Data;
using UserOnboardingApi.DTOs;
using UserOnboardingApi.Models;
using UserOnboardingApi.Utils;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET");

// Add services
// Use in-memory SQL Server for development/testing
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UserOnboardingDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
})
.AddJwtBearer("JwtBearer", options =>
{
    var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? builder.Configuration["Jwt:Secret"];
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(jwtSecret ?? "")),
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Seed admin user at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Users.Any(u => u.Username == "admin"))
    {
        db.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Email = "admin@local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("abc12345"),
            Status = UserStatus.Approved,
            CreatedAt = DateTime.UtcNow,
            ApprovedAt = DateTime.UtcNow,
            IsAdmin = true
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("FrontendPolicy");

// Registration endpoint
app.MapPost("/register", async (RegisterRequest req, AppDbContext db) =>
{
    if (await db.Users.AnyAsync(u => u.Username == req.Username || u.Email == req.Email))
        return Results.BadRequest("Username or email already exists.");

    var user = new User
    {
        Id = Guid.NewGuid(),
        Username = req.Username,
        Email = req.Email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
        Status = UserStatus.Pending,
        CreatedAt = DateTime.UtcNow
    };
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Ok(new { user.Id, user.Status });
});

// Login endpoint
app.MapPost("/login", async (LoginRequest req, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
    if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        return Results.BadRequest("Invalid credentials.");
    if (user.Status != UserStatus.Approved)
        return Results.BadRequest($"User status: {user.Status}");
    var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ??
        builder.Configuration["Jwt:Secret"];
    if (string.IsNullOrEmpty(jwtSecret))
        return Results.Problem("JWT secret is not configured.");
    var token = JwtHelper.GenerateToken(user, jwtSecret);
    return Results.Ok(new { Token = token, user.Id, user.Status });
});

// Status endpoint
app.MapGet("/status/{id}", async (Guid id, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(id);
    if (user == null) return Results.NotFound();
    return Results.Ok(new { user.Id, user.Username, user.Status });
});

// Admin: Get pending users
app.MapGet("/admin/pending", async (AppDbContext db) =>
{
    var pending = await db.Users.Where(u => u.Status == UserStatus.Pending).ToListAsync();
    return Results.Ok(pending.Select(u => new { u.Id, u.Username, u.Email, u.CreatedAt }));
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

// Admin: Approve user
app.MapPost("/admin/approve/{id}", async (Guid id, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(id);
    if (user == null) return Results.NotFound();
    user.Status = UserStatus.Approved;
    user.ApprovedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();
    return Results.Ok(new { user.Id, user.Status });
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

// Admin: Reject user
app.MapPost("/admin/reject/{id}", async (Guid id, AppDbContext db) =>
{
    var user = await db.Users.FindAsync(id);
    if (user == null) return Results.NotFound();
    user.Status = UserStatus.Rejected;
    user.RejectedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();
    return Results.Ok(new { user.Id, user.Status });
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
