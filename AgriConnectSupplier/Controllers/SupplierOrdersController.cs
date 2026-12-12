
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriConnectSupplier.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplierOrdersController : ControllerBase
    {
        private readonly ISupplierOrderService _service;

        public SupplierOrdersController(
            ISupplierOrderService service)
        {
            _service = service;
        }

        // GET AUTHENTICATED USER ID

        private int GetCurrentUserId()
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return int.TryParse(userId, out int id) && id > 0
                ? id
                : 0;
        }

        // GET ALL ORDERS BELONGING TO SUPPLIER

        [HttpGet]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetAll()
        {
            var supplierId = GetCurrentUserId();

            if (supplierId <= 0)
                return Unauthorized();

            var orders = await _service.GetAllAsync();

            return Ok(orders.Where(o =>
                o.SupplierId == supplierId));
        }

        // GET SUPPLIER ORDER BY ID

        [HttpGet("{id}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId <= 0)
                return Unauthorized();

            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            if (result.SupplierId != supplierId)
                return Forbid();

            return Ok(result);
        }

        // GET ALL ORDERS BELONGING TO FARMER

        [HttpGet("farmer")]
        [Authorize(
            AuthenticationSchemes = "FarmerBearer",
            Roles = "Farmer")]
        public async Task<IActionResult> GetFarmerOrders()
        {
            var farmerId = GetCurrentUserId();

            if (farmerId <= 0)
                return Unauthorized();

            var orders = await _service.GetAllAsync();

            return Ok(orders.Where(o =>
                o.FarmerId == farmerId));
        }

        // GET FARMER ORDER BY ID

        [HttpGet("farmer/{id}")]
        [Authorize(
            AuthenticationSchemes = "FarmerBearer",
            Roles = "Farmer")]
        public async Task<IActionResult> GetFarmerOrderById(
            int id)
        {
            var farmerId = GetCurrentUserId();

            if (farmerId <= 0)
                return Unauthorized();

            var order = await _service.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            if (order.FarmerId != farmerId)
                return Forbid("FarmerBearer");

            return Ok(order);
        }

        // BLOCK DIRECT ORDER CREATION

        [HttpPost]
        [Authorize(Roles = "Supplier")]
        public IActionResult Create(
            CreateSupplierOrderDto dto)
        {
            return Conflict(new
            {
                message =
                    "Orders must be created through farmer quotation confirmation."
            });
        }

        // FARMER CONFIRMS APPROVED QUOTATION

        [HttpPost("confirm")]
        [Authorize(
            AuthenticationSchemes = "FarmerBearer",
            Roles = "Farmer")]
        public async Task<IActionResult> ConfirmQuotation(
            ConfirmQuotationDto dto)
        {
            var farmerId = GetCurrentUserId();

            if (farmerId <= 0)
                return Unauthorized();

            try
            {
                var result =
                    await _service.ConfirmQuotationAsync(
                        farmerId, dto);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message =
                        "Farmer API is currently unavailable."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message =
                        "Farmer API request timed out."
                });
            }
        }

        // SUPPLIER UPDATES DELIVERY STATUS

        [HttpPut("{id}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> Update(
            int id,
            UpdateSupplierOrderDto dto)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId <= 0)
                return Unauthorized();

            var order = await _service.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            if (order.SupplierId != supplierId)
                return Forbid();

            try
            {
                return await _service.UpdateAsync(id, dto)
                    ? NoContent()
                    : NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // PREVENT UNSAFE ORDER DELETION

        [HttpDelete("{id}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId <= 0)
                return Unauthorized();

            var order = await _service.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            if (order.SupplierId != supplierId)
                return Forbid();

            try
            {
                return await _service.DeleteAsync(id)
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
    }
}
