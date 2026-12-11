
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Farmer")]
    public class FarmerOrdersController : ControllerBase
    {
        private readonly IFarmerOrderService _orderService;

        public FarmerOrdersController(
            IFarmerOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET AUTHENTICATED FARMER ID
        private int GetCurrentFarmerId()
        {
            var farmerId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return int.TryParse(farmerId, out int id)
                && id > 0 ? id : 0;
        }

        // GET: api/FarmerOrders
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId <= 0)
                return Unauthorized();

            var orders =
                await _orderService.GetAllOrdersAsync();

            return Ok(orders.Where(o =>
                o.FarmerId == farmerId));
        }

        // GET: api/FarmerOrders/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId <= 0)
                return Unauthorized();

            var order =
                await _orderService.GetOrderByIdAsync(id);

            if (order == null ||
                order.FarmerId != farmerId)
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
            var farmerId = GetCurrentFarmerId();

            if (farmerId <= 0)
                return Unauthorized();

            if (dto.FarmerId != farmerId)
                return Forbid();

            try
            {
                var order =
                    await _orderService.CreateOrderAsync(dto);

                return CreatedAtAction(
                    nameof(GetOrderById),
                    new { id = order.FarmerOrderId },
                    order);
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

        // PUT: api/FarmerOrders/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateOrder(
            int id,
            [FromBody] UpdateFarmerOrderDto dto)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId <= 0)
                return Unauthorized();

            var order =
                await _orderService.GetOrderByIdAsync(id);

            if (order == null ||
                order.FarmerId != farmerId)
            {
                return NotFound(new
                {
                    message = "Farmer order not found."
                });
            }

            var updated =
                await _orderService.UpdateOrderAsync(id, dto);

            if (!updated)
            {
                return Conflict(new
                {
                    message =
                        "Only pending orders with valid quantities can be updated."
                });
            }

            return Ok(new
            {
                message = "Farmer order updated successfully."
            });
        }

        // PATCH: api/FarmerOrders/1/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateOrderStatus(
            int id,
            [FromBody] UpdateFarmerOrderStatusDto dto)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId <= 0)
                return Unauthorized();

            var order =
                await _orderService.GetOrderByIdAsync(id);

            if (order == null ||
                order.FarmerId != farmerId)
            {
                return NotFound(new
                {
                    message = "Farmer order not found."
                });
            }

            var updated =
                await _orderService.UpdateOrderStatusAsync(
                    id, farmerId, dto);

            if (!updated)
            {
                return Conflict(new
                {
                    message =
                        "Invalid status transition, insufficient stock or concurrent update."
                });
            }

            var updatedOrder =
                await _orderService.GetOrderByIdAsync(id);

            return Ok(updatedOrder);
        }

        // DELETE: api/FarmerOrders/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId <= 0)
                return Unauthorized();

            var order =
                await _orderService.GetOrderByIdAsync(id);

            if (order == null ||
                order.FarmerId != farmerId)
            {
                return NotFound(new
                {
                    message = "Farmer order not found."
                });
            }

            var deleted =
                await _orderService.DeleteOrderAsync(id);

            if (!deleted)
            {
                return Conflict(new
                {
                    message =
                        "Only pending orders can be deleted."
                });
            }

            return NoContent();
        }
    }
}
