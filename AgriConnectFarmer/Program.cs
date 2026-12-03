using Scalar.AspNetCore;
using AgriConnectFarmer.Data;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<FarmerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FarmerConnection")
    )
);

builder.Services.AddScoped<IFarmerService, FarmerService>();

// Register Crop Listing Service
builder.Services.AddScoped<ICropListingService, CropListingService>();

// Register Supply Request Service
builder.Services.AddScoped<ISupplyRequestService, SupplyRequestService>();

// Register Farmer Order Service
builder.Services.AddScoped<IFarmerOrderService, FarmerOrderService>();


var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT signing key is not configured."
    );

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = "AgriConnectFarmer",
                ValidAudience = "AgriConnectFrontend",

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                ),

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(
                "http://127.0.0.1:5500",
                "http://localhost:5500"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "AgriConnect Farmer API v1"
        );

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("FrontendPolicy");

// Enable JWT Authentication
app.UseAuthentication();

// Enable Authorization
app.UseAuthorization();

// Map API Controllers
app.MapControllers();

// Run Application
app.Run();
