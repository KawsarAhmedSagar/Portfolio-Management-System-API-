using PortfolioManagement.Helpers;
using PortfolioManagement.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// AES key (same key as User Management) from appsettings.json -> Encryption:Key
AESEncryption.Init(builder.Configuration["Encryption:Key"]
    ?? throw new InvalidOperationException("Encryption:Key is missing in appsettings.json"));

// Add services
builder.Services.AddControllers();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();

// Portfolio module services (add here step by step)
builder.Services.AddScoped<MasterService>();
builder.Services.AddScoped<TradeFileStore>();      // trade share (FileLocations:TradeFile)
builder.Services.AddScoped<FileUploadService>();   // Portfolio File Upload
builder.Services.AddScoped<MarketPriceService>();  // Market Price Update
builder.Services.AddScoped<FundEntryService>();    // Fund Entry
builder.Services.AddScoped<FundTransEntryService>(); // Fund Transaction Entry
builder.Services.AddScoped<AllCompInfoService>();   // Company Information (AllCompInfo)
builder.Services.AddScoped<BookCloserService>();    // Book Closer Entry
// builder.Services.AddScoped<HowlaService>();



// JWT config
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.Request.Headers["Authorization"]
                .ToString()
                .Replace("Bearer ", "")
                .Trim();

            if (!string.IsNullOrEmpty(token))
            {
                context.Token = token;

                // Logged-out token
                if (TokenStore.BlacklistedTokens.ContainsKey(token))
                {
                    context.Fail("Token has been revoked");
                }
            }

            return Task.CompletedTask;
        }
    };
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        // for test server
        //policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "http://192.168.61.52:3000", "http://192.168.61.52:3001", "http://172.16.188.5:<PORT>")
        //     .AllowAnyHeader()
        //     .AllowAnyMethod()
        //     .AllowCredentials();

        // for live server


        policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "http://192.168.61.52:3000", "http://192.168.61.52:3001")
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials();
    });
});


var app = builder.Build();


app.UseCors("AllowReactApp");

// Any error not caught in a controller: log it and send the message to the page as { error },
// after CORS so the browser can read it (instead of a bare "HTTP 500").
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
        if (!context.Response.HasStarted)
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { error = "Server error: " + (ex.InnerException?.Message ?? ex.Message) });
        }
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
