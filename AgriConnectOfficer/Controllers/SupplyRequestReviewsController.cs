using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectOfficer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplyRequestReviewsController : ControllerBase
    {
        private readonly ISupplyRequestReviewService _service;

        public SupplyRequestReviewsController(
            ISupplyRequestReviewService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _service.GetByIdAsync(id);
            return review == null ? NotFound() : Ok(review);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplyRequestReviewDto dto)
        {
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
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] UpdateSupplyRequestReviewDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
