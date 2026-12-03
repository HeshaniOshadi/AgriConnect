
using System;
using System.Collections.Generic;
using System.Text;

using AgriConnectSupplier.Data;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// 1. CONTROLLERS
builder.Services.AddControllers();

// 2. DATABASE CONNECTION
string? connectionString =
    builder.Configuration.GetConnectionString(
        "SupplierConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "SupplierConnection is missing.");
}

builder.Services.AddDbContext<SupplierDbContext>(
    options => options.UseSqlServer(connectionString));

// 3. DEPENDENCY INJECTION
builder.Services.AddScoped<
    ISupplierService, SupplierService>();

builder.Services.AddScoped<
    ISupplyProductService, SupplyProductService>();

builder.Services.AddScoped<
    ISupplierQuotationService, SupplierQuotationService>();

builder.Services.AddScoped<
    ISupplierOrderService, SupplierOrderService>();

// 4. JWT CONFIGURATION
string? jwtKey = builder.Configuration["Jwt:Key"];
string? jwtIssuer = builder.Configuration["Jwt:Issuer"];
string? jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT configuration is missing.");
}

// 5. JWT AUTHENTICATION
builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });

// 6. AUTHORIZATION
builder.Services.AddAuthorization();

// 7. SWAGGER
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgriConnect Supplier API",
        Version = "v1",
        Description = "Supplier Management API"
    });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Enter your JWT token"
        });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer",
                document
            )] = new List<string>()
        });
});

// 8. CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://127.0.0.1:5500",
            "http://localhost:5500"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

// 9. BUILD APPLICATION
var app = builder.Build();

// 10. SWAGGER MIDDLEWARE
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 11. MIDDLEWARE
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// 12. MAP CONTROLLERS
app.MapControllers();

// 13. RUN APPLICATION
app.Run();
