
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Farmer")]
    public class FarmersController : ControllerBase
    {
        private readonly IFarmerService _farmerService;

        public FarmersController(IFarmerService farmerService)
        {
            _farmerService = farmerService;
        }

        // Get logged-in Farmer ID from JWT
        private int? GetLoggedInFarmerId()
        {
            var farmerIdClaim =
                User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (farmerIdClaim == null ||
                !int.TryParse(farmerIdClaim.Value, out int farmerId))
            {
                return null;
            }

            return farmerId;
        }

        // GET: api/Farmers
        // Return only the logged-in Farmer
        [HttpGet]
        public async Task<IActionResult> GetAllFarmers()
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
            {
                return Unauthorized();
            }

            var farmer = await _farmerService
                .GetFarmerByIdAsync(farmerId.Value);

            if (farmer == null)
            {
                return NotFound();
            }

            return Ok(new[] { farmer });
        }

        // GET: api/Farmers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFarmerById(int id)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
            {
                return Unauthorized();
            }

            if (farmerId.Value != id)
            {
                return Forbid();
            }

            var farmer = await _farmerService
                .GetFarmerByIdAsync(id);

            if (farmer == null)
            {
                return NotFound();
            }

            return Ok(farmer);
        }

        // POST: api/Farmers
        // Public Farmer Registration
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateFarmer(
            [FromBody] CreateFarmerDto dto)
        {
            var farmer = await _farmerService
                .CreateFarmerAsync(dto);

            return CreatedAtAction(
                nameof(GetFarmerById),
                new { id = farmer.FarmerId },
                farmer
            );
        }

        // PUT: api/Farmers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFarmer(
            int id,
            [FromBody] UpdateFarmerDto dto)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
            {
                return Unauthorized();
            }

            if (farmerId.Value != id)
            {
                return Forbid();
            }

            var farmer = await _farmerService
                .UpdateFarmerAsync(id, dto);

            if (farmer == null)
            {
                return NotFound();
            }

            return Ok(farmer);
        }

        // DELETE: api/Farmers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFarmer(int id)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
            {
                return Unauthorized();
            }

            if (farmerId.Value != id)
            {
                return Forbid();
            }

            var deleted = await _farmerService
                .DeleteFarmerAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
