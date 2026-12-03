
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IFarmerService _farmerService;
        private readonly IConfiguration _configuration;

        public AuthController(
            IFarmerService farmerService,
            IConfiguration configuration)
        {
            _farmerService = farmerService;
            _configuration = configuration;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] FarmerLoginDto dto)
        {
            var farmer = await _farmerService
                .ValidateFarmerLoginAsync(dto);

            if (farmer == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            // Get JWT signing key from configuration
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT signing key is not configured."
                );

            // Create farmer identity claims
            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    farmer.FarmerId.ToString()
                ),
                new Claim(
                    JwtRegisteredClaimNames.Email,
                    farmer.Email
                ),
                new Claim(
                    ClaimTypes.Role,
                    "Farmer"
                ),
                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()
                )
            };

            // Create signing credentials
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            // Set token expiration
            var expiresAt = DateTime.UtcNow.AddMinutes(30);

            // Generate JWT token
            var token = new JwtSecurityToken(
                issuer: "AgriConnectFarmer",
                audience: "AgriConnectFrontend",
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                message = "Farmer login successful.",
                token = tokenString,
                tokenType = "Bearer",
                expiresAt = expiresAt,
                farmer = farmer
            });
        }
    }
}
