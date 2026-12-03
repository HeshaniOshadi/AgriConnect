using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectSupplier.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Supplier")]
    public class SupplyProductsController : ControllerBase
    {
        private readonly ISupplyProductService _service;

        public SupplyProductsController(
            ISupplyProductService service)
        {
            _service = service;
        }

        private int? GetCurrentSupplierId()
        {
            var supplierId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (int.TryParse(supplierId, out int id))
                return id;

            return null;
        }

        // GET: api/SupplyProducts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var supplierId = GetCurrentSupplierId();

            if (supplierId == null)
                return Unauthorized();

            var products = await _service
                .GetBySupplierIdAsync(supplierId.Value);

            return Ok(products);
        }

        // GET: api/SupplyProducts/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplierId = GetCurrentSupplierId();

            if (supplierId == null)
                return Unauthorized();

            var product = await _service
                .GetOwnedProductAsync(
                    id, supplierId.Value);

            if (product == null)
                return NotFound(new
                {
                    message = "Product not found."
                });

            return Ok(product);
        }

        // POST: api/SupplyProducts
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplyProductDto dto)
        {
            var supplierId = GetCurrentSupplierId();

            if (supplierId == null)
                return Unauthorized();

            try
            {
                // Always use authenticated Supplier ID.
                // Ignore SupplierId supplied in request body.
                var result = await _service
                    .CreateForSupplierAsync(
                        supplierId.Value, dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.SupplyProductId },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/SupplyProducts/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupplyProductDto dto)
        {
            var supplierId = GetCurrentSupplierId();

            if (supplierId == null)
                return Unauthorized();

            var updated = await _service
                .UpdateOwnedProductAsync(
                    id, supplierId.Value, dto);

            if (!updated)
                return NotFound(new
                {
                    message = "Product not found."
                });

            return NoContent();
        }

        // DELETE: api/SupplyProducts/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplierId = GetCurrentSupplierId();

            if (supplierId == null)
                return Unauthorized();

            var deleted = await _service
                .DeleteOwnedProductAsync(
                    id, supplierId.Value);

            if (!deleted)
                return NotFound(new
                {
                    message = "Product not found."
                });

            return NoContent();
        }
    }
}
