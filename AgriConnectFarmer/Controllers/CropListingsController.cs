using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Farmer")]
    public class CropListingsController : ControllerBase
    {
        private readonly ICropListingService _cropService;

        public CropListingsController(ICropListingService cropService)
        {
            _cropService = cropService;
        }

        // Get logged-in Farmer ID from JWT
        private int? GetLoggedInFarmerId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub");

            if (claim == null ||
                !int.TryParse(claim.Value, out int farmerId))
            {
                return null;
            }

            return farmerId;
        }

        // GET: api/croplistings
        // Show only logged-in Farmer's crops
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
                return Unauthorized();

            var crops = await _cropService
                .GetAllCropListingsAsync();

            var ownCrops = crops
                .Where(c => c.FarmerId == farmerId.Value)
                .ToList();

            return Ok(ownCrops);
        }

        // GET: api/croplistings/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
                return Unauthorized();

            var crop = await _cropService
                .GetCropListingByIdAsync(id);

            if (crop == null)
                return NotFound(new
                {
                    message = "Crop listing not found."
                });

            if (crop.FarmerId != farmerId.Value)
                return Forbid();

            return Ok(crop);
        }

        // POST: api/croplistings
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCropListingDto dto)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
                return Unauthorized();

            // Prevent creating crops for another Farmer
            if (dto.FarmerId != farmerId.Value)
                return Forbid();

            try
            {
                var crop = await _cropService
                    .CreateCropListingAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = crop.CropListingId },
                    crop
                );
            }
            catch (KeyNotFoundException)
            {
                return BadRequest(new
                {
                    message = "Farmer not found."
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Unable to create crop listing."
                });
            }
        }

        // PUT: api/croplistings/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateCropListingDto dto)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
                return Unauthorized();

            // Check crop ownership before updating
            var existingCrop = await _cropService
                .GetCropListingByIdAsync(id);

            if (existingCrop == null)
                return NotFound(new
                {
                    message = "Crop listing not found."
                });

            if (existingCrop.FarmerId != farmerId.Value)
                return Forbid();

            var updated = await _cropService
                .UpdateCropListingAsync(id, dto);

            if (!updated)
                return NotFound(new
                {
                    message = "Crop listing not found."
                });

            return Ok(new
            {
                message = "Crop listing updated successfully."
            });
        }

        // DELETE: api/croplistings/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var farmerId = GetLoggedInFarmerId();

            if (farmerId == null)
                return Unauthorized();

            // Check crop ownership before deleting
            var existingCrop = await _cropService
                .GetCropListingByIdAsync(id);

            if (existingCrop == null)
                return NotFound(new
                {
                    message = "Crop listing not found."
                });

            if (existingCrop.FarmerId != farmerId.Value)
                return Forbid();

            var deleted = await _cropService
                .DeleteCropListingAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    message = "Crop listing not found."
                });

            return NoContent();
        }
    }
}
