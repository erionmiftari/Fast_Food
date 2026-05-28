using Airbnb.Api.Configuration;
using Airbnb.Api.Services;
using Airbnb.Data;
using Airbnb.Models;
using Airbnb.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddControllers();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection(UploadOptions.SectionName));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

var rawConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=../Data/airbnb.db";
var connectionString = ResolveSqliteConnectionString(builder.Environment.ContentRootPath, rawConnectionString);

var csvSeedOptions = builder.Configuration
    .GetSection(CsvSeedOptions.SectionName)
    .Get<CsvSeedOptions>() ?? new CsvSeedOptions();

var listingsCsvPath = ResolvePath(builder.Environment.ContentRootPath, csvSeedOptions.ListingsPath);
var usersCsvPath = ResolvePath(builder.Environment.ContentRootPath, csvSeedOptions.UsersPath);

builder.Services.AddDbContext<AirbnbDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<IRepository<Listing>, SqlListingRepository>();
builder.Services.AddScoped<ListingService>();
builder.Services.AddScoped<IUserRepository, SqlUserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<ListingImageStorageService>();
builder.Services.AddSingleton<MessageRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AirbnbDbContext>();
    DatabaseBootstrapper.EnsureSchema(dbContext);
    DatabaseSeeder.EnsureCreatedAndSeedFromCsv(dbContext, listingsCsvPath, usersCsvPath);
}

app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

static string ResolvePath(string contentRootPath, string configuredPath)
{
    if (Path.IsPathRooted(configuredPath))
    {
        return configuredPath;
    }

    return Path.GetFullPath(Path.Combine(contentRootPath, configuredPath));
}

static string ResolveSqliteConnectionString(string contentRootPath, string rawConnectionString)
{
    var builder = new SqliteConnectionStringBuilder(rawConnectionString);

    if (!string.IsNullOrWhiteSpace(builder.DataSource) && !Path.IsPathRooted(builder.DataSource))
    {
        builder.DataSource = Path.GetFullPath(Path.Combine(contentRootPath, builder.DataSource));
    }

    return builder.ToString();
}
