using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using DiaryApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using DiaryApi.Data;
using DiaryApi.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection is missing."));
connectionString.DataSource = Path.GetFullPath(
    connectionString.DataSource, builder.Environment.ContentRootPath);

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddPolicy("DiaryFrontend", policy =>
    policy.WithOrigins("http://localhost:5174", "http://127.0.0.1:5174")
        .WithHeaders("Content-Type", "Authorization")
        .WithMethods("GET", "POST", "PUT", "DELETE")));
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString.ToString()));
builder.Services.AddScoped<IDiaryService, DiaryService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwtSection = builder.Configuration.GetSection("Jwt");
var configuredKey = jwtSection["Key"];
var keyBytes = configuredKey is null && builder.Environment.IsDevelopment()
    ? RandomNumberGenerator.GetBytes(32)
    : Encoding.UTF8.GetBytes(configuredKey ?? "");
if (keyBytes.Length < 32)
    throw new InvalidOperationException("Jwt:Key must contain at least 32 bytes.");

var jwt = new JwtSettings(
    jwtSection["Issuer"] ?? "DiaryApi",
    jwtSection["Audience"] ?? "DiaryFrontend",
    new SymmetricSecurityKey(keyBytes),
    jwtSection.GetValue("ExpiresMinutes", 60));

builder.Services.AddSingleton(jwt);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwt.SigningKey,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization(options => options.AddPolicy("DiaryUser", policy =>
    policy.RequireAuthenticatedUser().RequireAssertion(context =>
        int.TryParse(context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) && id > 0)));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DiaryFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
