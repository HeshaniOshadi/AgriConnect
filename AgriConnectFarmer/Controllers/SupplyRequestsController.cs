
using System.Security.Claims;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgriConnectFarmer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplyRequestsController : ControllerBase
    {
        private readonly ISupplyRequestService _service;

        public SupplyRequestsController(
            ISupplyRequestService service)
        {
            _service = service;
        }

        // GET AUTHENTICATED FARMER ID

        private int? GetCurrentFarmerId()
        {
            var farmerId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return int.TryParse(farmerId, out int id)
                && id > 0
                ? id
                : null;
        }

        // GET ALL SUPPLY REQUESTS - FARMER ONLY

        [HttpGet]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> GetAll()
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null)
                return Forbid();

            var requests = await _service.GetAllAsync();

            return Ok(requests.Where(r =>
                r.FarmerId == farmerId.Value));
        }

        // GET APPROVED REQUESTS - SUPPLIER ONLY

        [HttpGet("approved")]
        [Authorize(
            AuthenticationSchemes = "SupplierBearer",
            Roles = "Supplier")]
        public async Task<IActionResult> GetApprovedRequests()
        {
            var supplierId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(supplierId, out int id) || id <= 0)
            {
                return Forbid("SupplierBearer");
            }

            var requests = await _service.GetAllAsync();

            var approvedRequests = requests
                .Where(r => r.Status == "Approved")
                .Select(r => new
                {
                    r.SupplyRequestId,
                    r.FarmerId,
                    r.SupplyName,
                    r.Quantity,
                    r.Description,
                    r.Status,
                    r.RequestedAt
                })
                .ToList();

            return Ok(approvedRequests);
        }

        // GET SUPPLY REQUEST BY ID - FARMER ONLY

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> GetById(int id)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null)
                return Forbid();

            var request = await _service.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            if (request.FarmerId != farmerId.Value)
                return Forbid();

            return Ok(request);
        }

        // CREATE SUPPLY REQUEST - FARMER ONLY

        [HttpPost]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplyRequestDto dto)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null ||
                farmerId.Value != dto.FarmerId)
            {
                return Forbid();
            }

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
                return BadRequest(new
                {
                    message = "Farmer not found."
                });
            }
        }

        // UPDATE SUPPLY REQUEST - FARMER ONLY

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupplyRequestDto dto)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null)
                return Forbid();

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            if (existing.FarmerId != farmerId.Value)
                return Forbid();

            if (existing.Status != "Pending")
            {
                return Conflict(new
                {
                    message =
                        "Only pending requests can be updated."
                });
            }

            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
            {
                return Conflict(new
                {
                    message =
                        "Request could not be updated."
                });
            }

            return Ok(new
            {
                message =
                    "Supply request updated successfully."
            });
        }

        // DELETE SUPPLY REQUEST - FARMER ONLY

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Delete(int id)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null)
                return Forbid();

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            if (existing.FarmerId != farmerId.Value)
                return Forbid();

            if (existing.Status != "Pending")
            {
                return Conflict(new
                {
                    message =
                        "Only pending requests can be deleted."
                });
            }

            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return Conflict(new
                {
                    message =
                        "Request could not be deleted."
                });
            }

            return NoContent();
        }

        // UPDATE SUPPLY REQUEST STATUS - OFFICER ONLY

        [HttpPatch("{id:int}/status")]
        [Authorize(
            AuthenticationSchemes = "OfficerBearer",
            Roles = "Officer")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateSupplyRequestStatusDto dto)
        {
            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                return BadRequest(new
                {
                    message =
                        "Status must be Approved or Rejected."
                });
            }

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = "Supply request not found."
                });
            }

            if (existing.Status == dto.Status)
            {
                return Ok(new
                {
                    message =
                        "Supply request status is already up to date.",
                    supplyRequestId = id,
                    status = existing.Status
                });
            }

            if (existing.Status != "Pending")
            {
                return Conflict(new
                {
                    message =
                        "Only pending requests can be reviewed."
                });
            }

            var updated = await _service.UpdateStatusAsync(
                id,
                dto.Status);

            if (!updated)
            {
                return Conflict(new
                {
                    message =
                        "Supply request status could not be updated."
                });
            }

            return Ok(new
            {
                message =
                    "Supply request status updated successfully.",
                supplyRequestId = id,
                status = dto.Status
            });
        }

        // FARMER CONFIRMS SUPPLIER QUOTATION

        [HttpPost("{id:int}/confirm")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> ConfirmQuotation(
            int id,
            [FromBody] ConfirmQuotationDto dto)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null)
                return Forbid();

            try
            {
                var result =
                    await _service.ConfirmQuotationAsync(
                        id,
                        farmerId.Value,
                        dto);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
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
                        "Supplier API is currently unavailable. Please retry."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message =
                        "Supplier API request timed out. Please retry."
                });
            }
            catch (System.Text.Json.JsonException)
            {
                return StatusCode(502, new
                {
                    message =
                        "Invalid response from Supplier API."
                });
            }
        }

        // SYNCHRONIZE SUPPLIER ORDER STATUS

        [HttpPost("{id:int}/synchronize")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> SynchronizeOrderStatus(
            int id)
        {
            var farmerId = GetCurrentFarmerId();

            if (farmerId == null)
                return Forbid();

            try
            {
                var result =
                    await _service.SynchronizeOrderStatusAsync(
                        id,
                        farmerId.Value);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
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
                        "Supplier API is currently unavailable. Please retry."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message =
                        "Supplier API request timed out. Please retry."
                });
            }
            catch (System.Text.Json.JsonException)
            {
                return StatusCode(502, new
                {
                    message =
                        "Invalid response from Supplier API."
                });
            }
        }
    }
}
