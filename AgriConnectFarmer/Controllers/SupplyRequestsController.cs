using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplyRequestsController : ControllerBase
    {
        private readonly ISupplyRequestService _service;

        public SupplyRequestsController(ISupplyRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests = await _service.GetAllAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _service.GetByIdAsync(id);

            if (request == null)
                return NotFound(new { message = "Supply request not found." });

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplyRequestDto dto)
        {
            try
            {
                var request = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = request.SupplyRequestId },
                    request);
            }
            catch (KeyNotFoundException)
            {
                return BadRequest(new { message = "Farmer not found." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] UpdateSupplyRequestDto dto)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(new { message = "Supply request not found." });

            if (existing.Status != "Pending")
                return Conflict(new { message = "Only pending requests can be updated." });

            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return Conflict(new { message = "Request could not be updated." });

            return Ok(new { message = "Supply request updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(new { message = "Supply request not found." });

            if (existing.Status != "Pending")
                return Conflict(new { message = "Only pending requests can be deleted." });

            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return Conflict(new { message = "Request could not be deleted." });

            return NoContent();
        }
    }
}
