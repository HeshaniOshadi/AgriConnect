
using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.Text;
using AgriConnectAdmin.Data;
using AgriConnectAdmin.IServices;
using AgriConnectAdmin.Models;
using AgriConnectAdmin.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


// ADD CONTROLLERS
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();


// DATABASE CONNECTION

var connectionString =
    builder.Configuration.GetConnectionString(
        "AdminConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "AdminConnection is missing.");
}

builder.Services.AddDbContext<AdminDbContext>(
    options =>
    {
        options.UseSqlServer(connectionString);
    });


// REGISTER SERVICES

builder.Services.AddScoped<
    IAdminService,
    AdminService>();

builder.Services.AddScoped<
    ISystemUserService,
    SystemUserService>();

builder.Services.AddScoped<
    IUserActivityLogService,
    UserActivityLogService>();

builder.Services.AddScoped<
    ISystemAnnouncementService,
    SystemAnnouncementService>();


// OFFICER API HTTP CLIENT

// OFFICER API HTTP CLIENT

builder.Services.AddHttpClient("OfficerApi", client =>
{
    var baseUrl =
        builder.Configuration["OfficerApi:BaseUrl"];

    if (string.IsNullOrWhiteSpace(baseUrl))
    {
        throw new InvalidOperationException(
            "OfficerApi:BaseUrl is missing.");
    }

    client.BaseAddress = new Uri(baseUrl);

    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() =>
    new HttpClientHandler
    {
        AllowAutoRedirect = false
    });

// JWT CONFIGURATION

var jwtKey = builder.Configuration["Jwt:Key"];

var jwtIssuer = builder.Configuration["Jwt:Issuer"];

var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey)
    || string.IsNullOrWhiteSpace(jwtIssuer)
    || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT configuration is missing.");
}

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT signing key must be at least 32 bytes.");
}


// JWT AUTHENTICATION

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


// AUTHORIZATION

builder.Services.AddAuthorization();


// OPENAPI CONFIGURATION FOR SCALAR

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "AgriConnect Admin API",

            Version = "v1",

            Description =
                "AgriConnect Administration Management API"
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
                "Bearer", document)] = new List<string>()
        });
});


// CORS CONFIGURATION

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "FrontendPolicy",
        policy =>
        {
            policy.WithOrigins(
                "http://127.0.0.1:5500",
                "http://localhost:5500"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});


// BUILD APPLICATION

var app = builder.Build();


// SEED INITIAL ADMIN ACCOUNT
// DEVELOPMENT ENVIRONMENT ONLY

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AdminDbContext>();

    var email =
        app.Configuration["InitialAdmin:Email"];

    var password =
        app.Configuration["InitialAdmin:Password"];

    if (!string.IsNullOrWhiteSpace(email)
        && !string.IsNullOrWhiteSpace(password)
        && password.Length >= 8)
    {
        email = email.Trim().ToLowerInvariant();

        // CHECK WHETHER ADMIN TABLE IS EMPTY

        bool adminExists =
            await context.Admins.AnyAsync();

        if (!adminExists)
        {
            var admin = new Admin
            {
                FullName = "System Administrator",

                Email = email,

                PhoneNumber = "",

                IsActive = true,

                CreatedAt = DateTime.UtcNow
            };


            // HASH INITIAL ADMIN PASSWORD

            var passwordHasher =
                new PasswordHasher<Admin>();

            admin.PasswordHash =
                passwordHasher.HashPassword(
                    admin,
                    password);


            // SAVE INITIAL ADMIN

            context.Admins.Add(admin);

            await context.SaveChangesAsync();

            Console.WriteLine(
                "Initial admin account created successfully.");
        }
        else
        {
            Console.WriteLine(
                "Admin records already exist. Seeding skipped.");
        }
    }
    else
    {
        Console.WriteLine(
            "Initial admin credentials are missing or invalid.");
    }
}


// ENABLE SCALAR API REFERENCE

if (app.Environment.IsDevelopment())
{
    // GENERATE OPENAPI JSON

    app.UseSwagger();

    // ENABLE SCALAR UI

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("AgriConnect Admin API");

        options.WithOpenApiRoutePattern(
            "/swagger/{documentName}/swagger.json");
    });

    // REDIRECT ROOT URL TO SCALAR

    app.MapGet("/", () =>
        Results.Redirect("/scalar/v1"))
        .ExcludeFromDescription();
}


// HTTPS REDIRECTION

app.UseHttpsRedirection();


// ROUTING

app.UseRouting();


// ENABLE CORS

app.UseCors("FrontendPolicy");


// AUTHENTICATION

app.UseAuthentication();


// AUTHORIZATION

app.UseAuthorization();


// MAP CONTROLLERS

app.MapControllers();


// RUN APPLICATION

app.Run();
