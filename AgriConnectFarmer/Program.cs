using Scalar.AspNetCore;
using System;
using System.Collections.Generic;
using System.Text;

using AgriConnectFarmer.Data;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Services;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

var connectionString =
    builder.Configuration.GetConnectionString(
        "FarmerConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "FarmerConnection is missing.");
}


var sqlConfig =
    new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(
        connectionString);

Console.WriteLine($"SQL Server: {sqlConfig.DataSource}");
Console.WriteLine($"Database: {sqlConfig.InitialCatalog}");
Console.WriteLine($"Windows Authentication: {sqlConfig.IntegratedSecurity}");


// REGISTER DATABASE CONTEXT

builder.Services.AddDbContext<FarmerDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});


// REGISTER SERVICES

builder.Services.AddScoped<
    IFarmerService, FarmerService>();

builder.Services.AddScoped<
    ICropListingService, CropListingService>();

builder.Services.AddScoped<
    ISupplyRequestService, SupplyRequestService>();

builder.Services.AddScoped<
    IFarmerOrderService, FarmerOrderService>();


// REGISTER HTTP CONTEXT ACCESSOR

builder.Services.AddHttpContextAccessor();


// SUPPLIER API CONNECTION

var supplierApiBaseUrl =
    builder.Configuration["SupplierApi:BaseUrl"]
    ?? "http://localhost:5078/";

builder.Services.AddHttpClient("SupplierApi", client =>
{
    client.BaseAddress = new Uri(supplierApiBaseUrl);

    client.Timeout = TimeSpan.FromSeconds(30);
});


// FARMER JWT CONFIGURATION

var farmerJwtKey =
    builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(farmerJwtKey) ||
    Encoding.UTF8.GetByteCount(farmerJwtKey) < 32)
{
    throw new InvalidOperationException(
        "Farmer JWT key is missing or invalid.");
}


// OFFICER JWT CONFIGURATION

var officerJwtKey =
    builder.Configuration["OfficerJwt:Key"];

var officerIssuer =
    builder.Configuration["OfficerJwt:Issuer"];

var officerAudience =
    builder.Configuration["OfficerJwt:Audience"];

if (string.IsNullOrWhiteSpace(officerJwtKey) ||
    string.IsNullOrWhiteSpace(officerIssuer) ||
    string.IsNullOrWhiteSpace(officerAudience) ||
    Encoding.UTF8.GetByteCount(officerJwtKey) < 32)
{
    throw new InvalidOperationException(
        "Officer JWT configuration is missing or invalid.");
}


// SUPPLIER JWT CONFIGURATION

var supplierJwtKey =
    builder.Configuration["SupplierJwt:Key"];

var supplierIssuer =
    builder.Configuration["SupplierJwt:Issuer"];

var supplierAudience =
    builder.Configuration["SupplierJwt:Audience"];

if (string.IsNullOrWhiteSpace(supplierJwtKey) ||
    string.IsNullOrWhiteSpace(supplierIssuer) ||
    string.IsNullOrWhiteSpace(supplierAudience) ||
    Encoding.UTF8.GetByteCount(supplierJwtKey) < 32)
{
    throw new InvalidOperationException(
        "Supplier JWT configuration is missing or invalid.");
}



builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)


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

                    ValidIssuer = "AgriConnectFarmer",
                    ValidAudience = "AgriConnectFrontend",

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(farmerJwtKey)),

                    ClockSkew = TimeSpan.Zero
                };
        })


    .AddJwtBearer("OfficerBearer", options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = officerIssuer,
                ValidAudience = officerAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(officerJwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    })

    .AddJwtBearer("SupplierBearer", options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = supplierIssuer,
                ValidAudience = supplierAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(supplierJwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });


builder.Services.AddAuthorization();


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "AgriConnect Farmer API",
            Version = "v1",
            Description =
                "AgriConnect Farmer Management API"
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


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(
                "http://127.0.0.1:5500",
                "http://localhost:5500")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.MapScalarApiReference("/scalar", options =>
    {
        options.WithTitle("AgriConnect Farmer API");

        options.WithOpenApiRoutePattern(
            "/swagger/{documentName}/swagger.json");
    });

    app.MapGet("/", () =>
        Results.Redirect("/scalar"))
        .ExcludeFromDescription();
}



app.UseHttpsRedirection();


app.UseRouting();

app.UseCors("FrontendPolicy");

app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();


app.Run();
