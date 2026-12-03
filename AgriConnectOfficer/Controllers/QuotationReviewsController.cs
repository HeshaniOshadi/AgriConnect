using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectOfficer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationReviewsController : ControllerBase
    {
        private readonly IQuotationReviewService _service;

        public QuotationReviewsController(
            IQuotationReviewService service)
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
            [FromBody] CreateQuotationReviewDto dto)
        {
            try
            {
                var review = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = review.QuotationReviewId },
                    review);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] UpdateQuotationReviewDto dto)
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
