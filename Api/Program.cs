using Api.Data;
using Api.Repositories;
using Api.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options => options.AddPolicy("AngularFrontend", policy => policy
    .WithOrigins("http://localhost:4200")
    .AllowAnyHeader()
    .AllowAnyMethod()));
builder.Services.AddOutputCache(options => options.AddPolicy("PublicProductReads", policy => policy
    .Expire(TimeSpan.FromSeconds(15))
    .SetVaryByQuery("categoryId", "page", "pageSize", "sortBy", "sortOrder")
    .Tag("product-data")));
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the access token returned by POST /auth/login."
    });
    options.OperationFilter<AuthorizeOperationFilter>();
});
var configuredSigningKey = builder.Configuration["Authentication:SigningKey"];
var signingKey = configuredSigningKey
    ?? Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
var issuer = builder.Configuration["Authentication:Issuer"] ?? "ReSkillAPI";
var audience = builder.Configuration["Authentication:Audience"] ?? "ReSkillAPI";
if (Encoding.UTF8.GetByteCount(signingKey) < 32)
    throw new InvalidOperationException("Authentication:SigningKey must be at least 32 characters.");
if (!builder.Environment.IsDevelopment() &&
    (string.IsNullOrWhiteSpace(configuredSigningKey) ||
     string.IsNullOrWhiteSpace(builder.Configuration["Authentication:AdminUsername"]) ||
     string.IsNullOrWhiteSpace(builder.Configuration["Authentication:AdminPassword"])))
    throw new InvalidOperationException("Configure Authentication:SigningKey, AdminUsername, and AdminPassword outside Development.");
builder.Services.AddSingleton(new JwtSettings(signingKey, issuer, audience));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        ValidateLifetime = true,
        NameClaimType = ClaimTypes.Name,
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.FromSeconds(30)
    });
builder.Services.AddAuthorization();

// The SQL file defines the database-first schema and inserts the sample rows on first run.
var databasePath = builder.Configuration["Database:Path"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "Data", "store.db");

builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

var app = builder.Build();
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
if (!File.Exists(databasePath))
{
    using var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={databasePath}");
    connection.Open();
    using var command = connection.CreateCommand();
    command.CommandText = File.ReadAllText(Path.Combine(app.Environment.ContentRootPath, "Data", "database.sql"));
    command.ExecuteNonQuery();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AngularFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();
app.MapControllers();

app.Run();
