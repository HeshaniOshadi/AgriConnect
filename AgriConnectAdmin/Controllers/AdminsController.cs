using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnectAdmin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminsController : ControllerBase
    {
        private readonly IAdminService _service;

        private readonly IConfiguration _configuration;


        // CONSTRUCTOR

        public AdminsController(
            IAdminService service,
            IConfiguration configuration)
        {
            _service = service;

            _configuration = configuration;
        }


        // GET ALL ADMINS

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }


        // GET ADMIN BY ID

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var admin =
                await _service.GetByIdAsync(id);

            return admin == null
                ? NotFound()
                : Ok(admin);
        }


        // CREATE ADMIN RECORD

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateAdminDto dto)
        {
            try
            {
                var admin =
                    await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = admin.AdminId },
                    admin);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(
                    new { message = ex.Message });
            }
        }


        // CREATE ADMIN ACCOUNT WITH PASSWORD

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            CreateAdminAccountDto dto)
        {
            try
            {
                var admin =
                    await _service.CreateAccountAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = admin.AdminId },
                    admin);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(
                    new { message = ex.Message });
            }
        }


        // ADMIN LOGIN

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginAdminDto dto)
        {
            var admin =
                await _service.LoginAsync(dto);


            // VALIDATE LOGIN DETAILS

            if (admin == null)
            {
                return Unauthorized(new
                {
                    message =
                        "Invalid email or password."
                });
            }


            // GET JWT CONFIGURATION

            var jwtKey =
                _configuration["Jwt:Key"];

            var jwtIssuer =
                _configuration["Jwt:Issuer"];

            var jwtAudience =
                _configuration["Jwt:Audience"];


            // VALIDATE JWT CONFIGURATION

            if (string.IsNullOrWhiteSpace(jwtKey)
                || string.IsNullOrWhiteSpace(jwtIssuer)
                || string.IsNullOrWhiteSpace(jwtAudience))
            {
                return StatusCode(500, new
                {
                    message =
                        "JWT configuration is missing."
                });
            }

            if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
            {
                return StatusCode(500, new
                {
                    message =
                        "Invalid JWT signing key configuration."
                });
            }


            // CREATE JWT CLAIMS

            var claims = new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    admin.AdminId.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    admin.Email),

                new Claim(
                    ClaimTypes.Role,
                    "Admin"),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };


            // CREATE SECURITY KEY

            var securityKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey));


            // CREATE SIGNING CREDENTIALS

            var credentials =
                new SigningCredentials(
                    securityKey,
                    SecurityAlgorithms.HmacSha256);


            // TOKEN EXPIRATION

            var expiresAt =
                DateTime.UtcNow.AddHours(2);


            // GENERATE JWT TOKEN

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,

                audience: jwtAudience,

                claims: claims,

                expires: expiresAt,

                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);


            // RETURN LOGIN RESPONSE

            return Ok(new
            {
                message = "Admin login successful.",

                admin,

                token = tokenString,

                expiresAt
            });
        }


        // GET LOGGED-IN ADMIN PROFILE

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var adminIdClaim =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)

                ?? User.FindFirstValue(
                    JwtRegisteredClaimNames.Sub);


            // VALIDATE ADMIN ID

            if (!int.TryParse(
                adminIdClaim, out int adminId))
            {
                return Unauthorized(new
                {
                    message = "Invalid admin token."
                });
            }


            // GET LOGGED-IN ADMIN

            var admin =
                await _service.GetByIdAsync(adminId);

            if (admin == null || !admin.IsActive)
            {
                return Unauthorized(new
                {
                    message =
                        "Admin account is unavailable."
                });
            }

            return Ok(admin);
        }


        // UPDATE ADMIN

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateAdminDto dto)
        {
            try
            {
                var updated =
                    await _service.UpdateAsync(id, dto);

                return updated
                    ? NoContent()
                    : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(
                    new { message = ex.Message });
            }
        }


        // DELETE ADMIN

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted =
                    await _service.DeleteAsync(id);

                return deleted
                    ? NoContent()
                    : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(
                    new { message = ex.Message });
            }
        }
    }
}
