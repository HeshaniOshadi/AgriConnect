using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectSupplier.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplierQuotationsController : ControllerBase
    {
        private readonly ISupplierQuotationService _service;

        public SupplierQuotationsController(
            ISupplierQuotationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateSupplierQuotationDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById),
                    new { id = result.QuotationId }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, UpdateSupplierQuotationDto dto)
        {
            try
            {
                return await _service.UpdateAsync(id, dto)
                    ? NoContent() : NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                return await _service.DeleteAsync(id)
                    ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
