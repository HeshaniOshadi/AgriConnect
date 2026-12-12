using Scalar.AspNetCore;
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

// 4. FARMER API COMMUNICATION

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient("FarmerApi", client =>
{
    client.BaseAddress =
        new Uri("http://localhost:5094/");

    client.Timeout = TimeSpan.FromSeconds(30);
});

// 5. SUPPLIER JWT CONFIGURATION

string? jwtKey =
    builder.Configuration["Jwt:Key"];

string? jwtIssuer =
    builder.Configuration["Jwt:Issuer"];

string? jwtAudience =
    builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience) ||
    Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Supplier JWT configuration is missing or invalid.");
}

// 6. OFFICER JWT CONFIGURATION

string? officerJwtKey =
    builder.Configuration["OfficerJwt:Key"];

string? officerJwtIssuer =
    builder.Configuration["OfficerJwt:Issuer"];

string? officerJwtAudience =
    builder.Configuration["OfficerJwt:Audience"];

if (string.IsNullOrWhiteSpace(officerJwtKey) ||
    string.IsNullOrWhiteSpace(officerJwtIssuer) ||
    string.IsNullOrWhiteSpace(officerJwtAudience) ||
    Encoding.UTF8.GetByteCount(officerJwtKey) < 32)
{
    throw new InvalidOperationException(
        "Officer JWT configuration is missing or invalid.");
}

// 7. FARMER JWT CONFIGURATION

string? farmerJwtKey =
    builder.Configuration["FarmerJwt:Key"];

string? farmerJwtIssuer =
    builder.Configuration["FarmerJwt:Issuer"];

string? farmerJwtAudience =
    builder.Configuration["FarmerJwt:Audience"];

if (string.IsNullOrWhiteSpace(farmerJwtKey) ||
    string.IsNullOrWhiteSpace(farmerJwtIssuer) ||
    string.IsNullOrWhiteSpace(farmerJwtAudience) ||
    Encoding.UTF8.GetByteCount(farmerJwtKey) < 32)
{
    throw new InvalidOperationException(
        "Farmer JWT configuration is missing or invalid.");
}

// 8. JWT AUTHENTICATION

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)

    // SUPPLIER AUTHENTICATION

    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        options =>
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
        })

    // OFFICER AUTHENTICATION

    .AddJwtBearer("OfficerBearer", options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = officerJwtIssuer,
                ValidAudience = officerJwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(officerJwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    })

    // FARMER AUTHENTICATION

    .AddJwtBearer("FarmerBearer", options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = farmerJwtIssuer,
                ValidAudience = farmerJwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(farmerJwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });

// 9. AUTHORIZATION

builder.Services.AddAuthorization();

// 10. OPENAPI DOCUMENTATION FOR SCALAR

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgriConnect Supplier API",
        Version = "v1",
        Description =
            "AgriConnect Supplier Management and Order API"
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

// 11. CORS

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

// 12. BUILD APPLICATION

var app = builder.Build();

// 13. SCALAR API REFERENCE

if (app.Environment.IsDevelopment())
{
    // Generate OpenAPI JSON

    app.UseSwagger();

    // Scalar API Reference UI

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("AgriConnect Supplier API");

        options.WithOpenApiRoutePattern(
            "/swagger/{documentName}/swagger.json");
    });

    // Automatically redirect root URL to Scalar

    app.MapGet("/", () =>
        Results.Redirect("/scalar/v1"))
        .ExcludeFromDescription();
}

// 14. MIDDLEWARE

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication();

app.UseAuthorization();

// 15. MAP CONTROLLERS

app.MapControllers();

// 16. RUN APPLICATION

app.Run();
