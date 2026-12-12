using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnectSupplier.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _service;
        private readonly IConfiguration _configuration;

        public SuppliersController(
            ISupplierService service,
            IConfiguration configuration)
        {
            _service = service;
            _configuration = configuration;
        }

        // GET: api/Suppliers
        // Restricted until an administrator endpoint is implemented.
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _service.GetAllAsync();
            return Ok(suppliers);
        }

        // GET: api/Suppliers/5
        [Authorize(Roles = "Supplier")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!IsCurrentSupplier(id))
            {
                return Forbid();
            }

            var result = await _service.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Supplier not found."
                });
            }

            return Ok(result);
        }

        // POST: api/Suppliers
        // Disabled to prevent creating accounts without passwords.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(
            [FromBody] CreateSupplierDto dto)
        {
            return StatusCode(403, new
            {
                message =
                    "Use /api/Suppliers/register to create a supplier account."
            });
        }

        // POST: api/Suppliers/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterSupplierDto dto)
        {
            try
            {
                var result = await _service.RegisterAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.SupplierId },
                    result
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/Suppliers/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginSupplierDto dto)
        {
            var supplier = await _service.LoginAsync(dto);

            if (supplier == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT key is missing.");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException(
                    "JWT issuer is missing.");

            var jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException(
                    "JWT audience is missing.");

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    supplier.SupplierId.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    supplier.Email),

                new Claim(
                    ClaimTypes.Role,
                    "Supplier"),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            var expiresAt = DateTime.UtcNow.AddHours(2);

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

            return Ok(new
            {
                message = "Supplier login successful.",
                supplier = supplier,
                token = tokenString,
                expiresAt = expiresAt
            });
        }

        // GET: api/Suppliers/me
        // Get the authenticated supplier's own profile.
        [Authorize(Roles = "Supplier")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var supplierId = GetCurrentSupplierId();

            if (supplierId == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid supplier identity."
                });
            }

            var supplier = await _service.GetByIdAsync(
                supplierId.Value);

            if (supplier == null)
            {
                return NotFound(new
                {
                    message = "Supplier not found."
                });
            }

            return Ok(supplier);
        }

        // PUT: api/Suppliers/5
        [Authorize(Roles = "Supplier")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupplierDto dto)
        {
            if (!IsCurrentSupplier(id))
            {
                return Forbid();
            }

            try
            {
                var updated = await _service.UpdateAsync(id, dto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Supplier not found."
                    });
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/Suppliers/5
        [Authorize(Roles = "Supplier")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsCurrentSupplier(id))
            {
                return Forbid();
            }

            try
            {
                var deleted = await _service.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Supplier not found."
                    });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // Read supplier ID from the validated JWT.
        private int? GetCurrentSupplierId()
        {
            var idClaim = User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value
            ?? User.FindFirst(
                JwtRegisteredClaimNames.Sub
            )?.Value;

            if (int.TryParse(idClaim, out int supplierId))
            {
                return supplierId;
            }

            return null;
        }

        // Check whether the requested supplier ID
        // matches the authenticated supplier.
        private bool IsCurrentSupplier(int supplierId)
        {
            return GetCurrentSupplierId() == supplierId;
        }
    }
}
