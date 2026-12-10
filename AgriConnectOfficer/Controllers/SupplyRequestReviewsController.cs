using System.Security.Claims;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgriConnectOfficer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Officer")]
    public class SupplyRequestReviewsController : ControllerBase
    {
        private readonly ISupplyRequestReviewService _service;

        public SupplyRequestReviewsController(
            ISupplyRequestReviewService service)
        {
            _service = service;
        }

        // GET AUTHENTICATED OFFICER ID

        private int? GetCurrentOfficerId()
        {
            var officerId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return int.TryParse(officerId, out int id)
                ? id
                : null;
        }

        // GET ALL REVIEWS

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        // GET REVIEW BY ID

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _service.GetByIdAsync(id);

            return review == null
                ? NotFound()
                : Ok(review);
        }

        // CREATE REVIEW

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplyRequestReviewDto dto)
        {
            var officerId = GetCurrentOfficerId();

            if (officerId == null ||
                officerId.Value != dto.OfficerId)
            {
                return Forbid();
            }

            try
            {
                var review = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = review.ReviewId },
                    review);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "Farmer API is unavailable."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message = "Farmer API request timed out."
                });
            }
        }

        // UPDATE REVIEW

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupplyRequestReviewDto dto)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = "Supply request review not found."
                });
            }

            var officerId = GetCurrentOfficerId();

            if (officerId == null ||
                officerId.Value != existing.OfficerId)
            {
                return Forbid();
            }

            try
            {
                var updated = await _service.UpdateAsync(id, dto);

                return updated
                    ? NoContent()
                    : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "Farmer API is unavailable."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message = "Farmer API request timed out."
                });
            }
        }

        // DELETE REVIEW

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound();
            }

            var officerId = GetCurrentOfficerId();

            if (officerId == null ||
                officerId.Value != existing.OfficerId)
            {
                return Forbid();
            }

            try
            {
                var deleted = await _service.DeleteAsync(id);

                return deleted
                    ? NoContent()
                    : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
