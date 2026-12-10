using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnectOfficer.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class OfficersController : ControllerBase
    {
        private readonly IOfficerService _service;
        private readonly IConfiguration _configuration;

        public OfficersController(
            IOfficerService service,
            IConfiguration configuration)
        {
            _service = service;
            _configuration = configuration;
        }


        // GET ALL OFFICERS - ADMIN ONLY

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }


        // GET OFFICER BY ID

        [HttpGet("{id:int}")]
        [Authorize(Policy = "AdminOrOfficer")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                var currentOfficerId = GetCurrentOfficerId();

                if (currentOfficerId != id)
                {
                    return Forbid();
                }
            }

            var officer = await _service.GetByIdAsync(id);

            return officer == null
                ? NotFound()
                : Ok(officer);
        }


        // CREATE OFFICER WITHOUT LOGIN ACCOUNT

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(
            [FromBody] CreateOfficerDto dto)
        {
            try
            {
                var officer = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = officer.OfficerId },
                    officer);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // CREATE OFFICER ACCOUNT WITH PASSWORD

        [HttpPost("register")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Register(
            [FromBody] CreateOfficerAccountDto dto)
        {
            try
            {
                var officer =
                    await _service.CreateAccountAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = officer.OfficerId },
                    officer);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // OFFICER LOGIN

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginOfficerDto dto)
        {
            var officer = await _service.LoginAsync(dto);

            if (officer == null)
            {
                return Unauthorized(new
                {
                    message =
                        "Invalid email or password, or account is inactive."
                });
            }

            var jwtKey = _configuration["Jwt:Key"];

            var jwtIssuer = _configuration["Jwt:Issuer"];

            var jwtAudience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(jwtKey)
                || string.IsNullOrWhiteSpace(jwtIssuer)
                || string.IsNullOrWhiteSpace(jwtAudience))
            {
                return StatusCode(500, new
                {
                    message = "JWT configuration is missing."
                });
            }

            var claims = new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    officer.OfficerId.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    officer.Email),

                new Claim(
                    ClaimTypes.Role,
                    "Officer"),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var expiresAt = DateTime.UtcNow.AddHours(2);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                message = "Officer login successful.",
                officer = officer,
                token = tokenString,
                expiresAt = expiresAt
            });
        }


        // GET LOGGED-IN OFFICER PROFILE

        [HttpGet("me")]
        [Authorize(Policy = "OfficerOnly")]
        public async Task<IActionResult> GetMe()
        {
            var officerId = GetCurrentOfficerId();

            if (officerId == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid officer identity."
                });
            }

            var officer =
                await _service.GetByIdAsync(officerId.Value);

            if (officer == null || !officer.IsActive)
            {
                return Unauthorized(new
                {
                    message = "Officer account is unavailable."
                });
            }

            return Ok(officer);
        }


        // UPDATE OFFICER - ADMIN ONLY

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateOfficerDto dto)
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
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // DELETE OFFICER - ADMIN ONLY

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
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
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // GET CURRENT OFFICER ID FROM JWT TOKEN

        private int? GetCurrentOfficerId()
        {
            var officerId =
                User.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst(
                    JwtRegisteredClaimNames.Sub)?.Value;

            if (int.TryParse(officerId, out int id)
                && id > 0)
            {
                return id;
            }

            return null;
        }
    }
}
