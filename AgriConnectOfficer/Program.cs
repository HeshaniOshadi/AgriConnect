using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

using AgriConnectOfficer.Data;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using AgriConnectOfficer.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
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
        "OfficerConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "OfficerConnection is missing.");
}

builder.Services.AddDbContext<OfficerDbContext>(
    options =>
    {
        options.UseSqlServer(connectionString);
    });


// REGISTER SERVICES

builder.Services.AddScoped<
    IOfficerService,
    OfficerService>();

builder.Services.AddScoped<
    ISupplyRequestReviewService,
    SupplyRequestReviewService>();

builder.Services.AddScoped<
    IQuotationReviewService,
    QuotationReviewService>();

builder.Services.AddScoped<
    IOfficerActivityLogService,
    OfficerActivityLogService>();


// FARMER API HTTP CLIENT

builder.Services.AddHttpClient("FarmerApi", client =>
{
    client.BaseAddress =
        new Uri("http://localhost:5094/");

    client.Timeout = TimeSpan.FromSeconds(30);
});


// SUPPLIER API HTTP CLIENT

builder.Services.AddHttpClient("SupplierApi", client =>
{
    client.BaseAddress =
        new Uri("http://localhost:5078/");

    client.Timeout = TimeSpan.FromSeconds(30);
});


// OFFICER JWT CONFIGURATION

var jwtKey = builder.Configuration["Jwt:Key"];

var jwtIssuer = builder.Configuration["Jwt:Issuer"];

var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey)
    || string.IsNullOrWhiteSpace(jwtIssuer)
    || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "Officer JWT configuration is missing.");
}

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Officer JWT signing key must be at least 32 bytes.");
}


// ADMIN JWT CONFIGURATION

var adminJwtKey =
    builder.Configuration["AdminJwt:Key"];

var adminJwtIssuer =
    builder.Configuration["AdminJwt:Issuer"];

var adminJwtAudience =
    builder.Configuration["AdminJwt:Audience"];

if (string.IsNullOrWhiteSpace(adminJwtKey)
    || string.IsNullOrWhiteSpace(adminJwtIssuer)
    || string.IsNullOrWhiteSpace(adminJwtAudience))
{
    throw new InvalidOperationException(
        "Admin JWT configuration is missing.");
}

if (Encoding.UTF8.GetByteCount(adminJwtKey) < 32)
{
    throw new InvalidOperationException(
        "Admin JWT signing key must be at least 32 bytes.");
}


// JWT AUTHENTICATION

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)

    // OFFICER JWT AUTHENTICATION

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ClockSkew = TimeSpan.Zero
        };
    })

    // ADMIN JWT AUTHENTICATION

    .AddJwtBearer("AdminBearer", options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer = adminJwtIssuer,

                ValidAudience = adminJwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(adminJwtKey)),

                ValidAlgorithms =
                    new[] { SecurityAlgorithms.HmacSha256 },

                ClockSkew = TimeSpan.Zero
            };
    });


// AUTHORIZATION POLICIES

builder.Services.AddAuthorization(options =>
{
    // ADMIN ONLY

    options.AddPolicy("AdminOnly", policy =>
    {
        policy.AddAuthenticationSchemes("AdminBearer");

        policy.RequireAuthenticatedUser();

        policy.RequireRole("Admin");
    });

    // OFFICER ONLY

    options.AddPolicy("OfficerOnly", policy =>
    {
        policy.AddAuthenticationSchemes(
            JwtBearerDefaults.AuthenticationScheme);

        policy.RequireAuthenticatedUser();

        policy.RequireRole("Officer");
    });

    // ADMIN OR OFFICER

    options.AddPolicy("AdminOrOfficer", policy =>
    {
        policy.AddAuthenticationSchemes(
            JwtBearerDefaults.AuthenticationScheme,
            "AdminBearer");

        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(context =>
            context.User.Identities.Any(identity =>
                identity.IsAuthenticated &&
                (
                    (
                        identity.HasClaim(
                            "iss", adminJwtIssuer)
                        &&
                        identity.HasClaim(
                            identity.RoleClaimType, "Admin")
                    )
                    ||
                    (
                        identity.HasClaim(
                            "iss", jwtIssuer)
                        &&
                        identity.HasClaim(
                            identity.RoleClaimType, "Officer")
                    )
                )));
    });
});


// OPENAPI CONFIGURATION FOR SCALAR

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "AgriConnect Officer API",

            Version = "v1",

            Description =
                "Agricultural Officer Management API"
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


// TEMPORARY LOCAL OFFICER ACCOUNT SETUP

if (args.Contains("--create-officer"))
{
    if (!app.Environment.IsDevelopment())
    {
        Console.WriteLine(
            "Account setup is only available in Development.");

        return;
    }

    using var scope = app.Services.CreateScope();

    var officerService = scope.ServiceProvider
        .GetRequiredService<IOfficerService>();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<OfficerDbContext>();

    // ONLY ALLOW INITIAL ACCOUNT CREATION

    if (await dbContext.Officers.AnyAsync())
    {
        Console.WriteLine(
            "An Officer account already exists.");

        return;
    }

    Console.WriteLine();
    Console.WriteLine("==============================");
    Console.WriteLine(" CREATE FIRST OFFICER ACCOUNT");
    Console.WriteLine("==============================");
    Console.WriteLine();

    Console.Write("Full Name: ");
    var fullName = Console.ReadLine() ?? "";

    Console.Write("Email: ");
    var email = Console.ReadLine() ?? "";

    Console.Write("Phone Number: ");
    var phone = Console.ReadLine() ?? "";

    Console.Write("Department: ");
    var department = Console.ReadLine() ?? "";

    Console.Write("Password: ");

    var password = new StringBuilder();

    while (true)
    {
        var key = Console.ReadKey(true);

        if (key.Key == ConsoleKey.Enter)
        {
            break;
        }

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
            {
                password.Length--;
            }

            continue;
        }

        if (!char.IsControl(key.KeyChar))
        {
            password.Append(key.KeyChar);
        }
    }

    Console.WriteLine();

    var dto = new CreateOfficerAccountDto
    {
        FullName = fullName,

        Email = email,

        PhoneNumber = phone,

        Department = department,

        Password = password.ToString()
    };

    password.Clear();

    // VALIDATE ACCOUNT DETAILS

    var validationResults =
        new List<ValidationResult>();

    var validationContext =
        new ValidationContext(dto);

    bool isValid = Validator.TryValidateObject(
        dto,
        validationContext,
        validationResults,
        true);

    if (!isValid)
    {
        Console.WriteLine();
        Console.WriteLine("Validation failed:");

        foreach (var error in validationResults)
        {
            Console.WriteLine(error.ErrorMessage);
        }

        return;
    }

    // CREATE OFFICER ACCOUNT

    try
    {
        var officer =
            await officerService.CreateAccountAsync(dto);

        Console.WriteLine();
        Console.WriteLine(
            "Officer account created successfully!");

        Console.WriteLine(
            $"Officer ID: {officer.OfficerId}");

        Console.WriteLine(
            $"Full Name: {officer.FullName}");

        Console.WriteLine(
            $"Email: {officer.Email}");

        Console.WriteLine(
            $"Department: {officer.Department}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }

    return;
}


// ENABLE SCALAR API REFERENCE

if (app.Environment.IsDevelopment())
{
    // GENERATE OPENAPI JSON

    app.UseSwagger();

    // ENABLE SCALAR UI

    app.MapScalarApiReference("/scalar", options =>
    {
        options.WithTitle("AgriConnect Officer API");

        options.WithOpenApiRoutePattern(
            "/swagger/{documentName}/swagger.json");
    });

    // REDIRECT ROOT URL TO SCALAR

    app.MapGet("/", () =>
        Results.Redirect("/scalar"))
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
