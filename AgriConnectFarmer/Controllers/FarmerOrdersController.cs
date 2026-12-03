using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FarmerOrdersController : ControllerBase
    {
        private readonly IFarmerOrderService _orderService;

        public FarmerOrdersController(
            IFarmerOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/FarmerOrders
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET: api/FarmerOrders/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Farmer order not found."
                });
            }

            return Ok(order);
        }

        // POST: api/FarmerOrders
        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateFarmerOrderDto dto)
        {
            try
            {
                var order = await _orderService.CreateOrderAsync(dto);

                return CreatedAtAction(
                    nameof(GetOrderById),
                    new { id = order.FarmerOrderId },
                    order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT: api/FarmerOrders/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(
            int id,
            [FromBody] UpdateFarmerOrderDto dto)
        {
            var updated = await _orderService.UpdateOrderAsync(id, dto);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Order not found or cannot be updated."
                });
            }

            return Ok(new
            {
                message = "Farmer order updated successfully."
            });
        }

        // DELETE: api/FarmerOrders/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var deleted = await _orderService.DeleteOrderAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Order not found or cannot be deleted."
                });
            }

            return NoContent();
        }
    }
}
