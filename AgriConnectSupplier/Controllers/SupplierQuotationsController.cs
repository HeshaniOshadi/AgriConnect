
using System.Security.Claims;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgriConnectSupplier.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplierQuotationsController : ControllerBase
    {
        private readonly ISupplierQuotationService _service;
        private readonly IHttpClientFactory _httpClientFactory;

        public SupplierQuotationsController(
            ISupplierQuotationService service,
            IHttpClientFactory httpClientFactory)
        {
            _service = service;
            _httpClientFactory = httpClientFactory;
        }

        // GET AUTHENTICATED USER ID

        private int? GetCurrentUserId()
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return int.TryParse(userId, out int id)
                && id > 0
                ? id
                : null;
        }

        // VERIFY FARMER SUPPLY REQUEST OWNERSHIP

        private async Task<FarmerSupplyRequestResponseDto>
            VerifyFarmerRequestAsync(
                int supplyRequestId,
                int farmerId)
        {
            if (supplyRequestId <= 0 || farmerId <= 0)
            {
                throw new ArgumentException(
                    "Invalid supply request or farmer ID.");
            }

            var authorization =
                Request.Headers["Authorization"].ToString();

            if (!AuthenticationHeaderValue.TryParse(
                    authorization, out var authHeader) ||
                authHeader == null ||
                !string.Equals(
                    authHeader.Scheme,
                    "Bearer",
                    StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                throw new UnauthorizedAccessException(
                    "Farmer authentication is required.");
            }

            var client =
                _httpClientFactory.CreateClient("FarmerApi");

            using var apiRequest = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/SupplyRequests/{supplyRequestId}");

            apiRequest.Headers.Authorization = authHeader;

            using var response =
                await client.SendAsync(apiRequest);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new KeyNotFoundException(
                    "Supply request not found.");
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized ||
                response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException(
                    "Access to this supply request is denied.");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    "Farmer API is currently unavailable.");
            }

            var request = await response.Content
                .ReadFromJsonAsync<FarmerSupplyRequestResponseDto>();

            if (request == null ||
                request.SupplyRequestId != supplyRequestId)
            {
                throw new HttpRequestException(
                    "Invalid Farmer API response.");
            }

            if (request.FarmerId != farmerId)
            {
                throw new UnauthorizedAccessException(
                    "Supply request does not belong to this farmer.");
            }

            return request;
        }

        // GET ALL QUOTATIONS - SUPPLIER ONLY

        [HttpGet]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetAll()
        {
            var supplierId = GetCurrentUserId();

            if (supplierId == null)
                return Forbid();

            var quotations = await _service.GetAllAsync();

            return Ok(quotations.Where(q =>
                q.SupplierId == supplierId.Value));
        }

        // GET QUOTATION BY ID - SUPPLIER ONLY

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId == null)
                return Forbid();

            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            if (result.SupplierId != supplierId.Value)
                return Forbid();

            return Ok(result);
        }

        // GET APPROVED QUOTATIONS FOR FARMER REQUEST

        [HttpGet("farmer/request/{supplyRequestId:int}")]
        [Authorize(
            AuthenticationSchemes = "FarmerBearer",
            Roles = "Farmer")]
        public async Task<IActionResult> GetFarmerQuotations(
            int supplyRequestId)
        {
            var farmerId = GetCurrentUserId();

            if (farmerId == null)
                return Forbid("FarmerBearer");

            try
            {
                var request =
                    await VerifyFarmerRequestAsync(
                        supplyRequestId,
                        farmerId.Value);

                if (request.Status != "Approved" &&
                    request.Status != "Confirmed" &&
                    request.Status != "Completed")
                {
                    return Conflict(new
                    {
                        message =
                            "Supply request has not been approved."
                    });
                }

                var quotations =
                    await _service.GetAllAsync();

                var approvedQuotations = quotations
                    .Where(q =>
                        q.SupplyRequestId == supplyRequestId &&
                        q.Status == "Approved")
                    .ToList();

                return Ok(approvedQuotations);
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
                return Forbid("FarmerBearer");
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
            catch (JsonException)
            {
                return StatusCode(502, new
                {
                    message =
                        "Invalid response from Farmer API."
                });
            }
        }

        // GET APPROVED QUOTATION BY ID - FARMER ONLY

        [HttpGet("farmer/{id:int}")]
        [Authorize(
            AuthenticationSchemes = "FarmerBearer",
            Roles = "Farmer")]
        public async Task<IActionResult> GetFarmerQuotationById(
            int id)
        {
            var farmerId = GetCurrentUserId();

            if (farmerId == null)
                return Forbid("FarmerBearer");

            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid quotation ID."
                });
            }

            try
            {
                var quotation =
                    await _service.GetByIdAsync(id);

                if (quotation == null)
                {
                    return NotFound(new
                    {
                        message = "Quotation not found."
                    });
                }

                var request =
                    await VerifyFarmerRequestAsync(
                        quotation.SupplyRequestId,
                        farmerId.Value);

                if (request.Status != "Approved" &&
                    request.Status != "Confirmed" &&
                    request.Status != "Completed")
                {
                    return Conflict(new
                    {
                        message =
                            "Supply request has not been approved."
                    });
                }

                if (quotation.Status != "Approved")
                {
                    return NotFound(new
                    {
                        message =
                            "Approved quotation not found."
                    });
                }

                return Ok(quotation);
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
                return Forbid("FarmerBearer");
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
            catch (JsonException)
            {
                return StatusCode(502, new
                {
                    message =
                        "Invalid response from Farmer API."
                });
            }
        }

        // CREATE QUOTATION - SUPPLIER ONLY

        [HttpPost]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> Create(
            [FromBody] CreateSupplierQuotationDto dto)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId == null ||
                supplierId.Value != dto.SupplierId)
            {
                return Forbid();
            }

            try
            {
                var result = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.QuotationId },
                    result);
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

        // UPDATE QUOTATION - SUPPLIER ONLY

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateSupplierQuotationDto dto)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId == null)
                return Forbid();

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            if (existing.SupplierId != supplierId.Value)
                return Forbid();

            if (existing.Status != "PendingReview")
            {
                return Conflict(new
                {
                    message =
                        "Only pending quotations can be updated."
                });
            }

            try
            {
                var updated =
                    await _service.UpdateAsync(id, dto);

                return updated
                    ? NoContent()
                    : Conflict(new
                    {
                        message =
                            "Quotation could not be updated."
                    });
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

        // DELETE QUOTATION - SUPPLIER ONLY

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplierId = GetCurrentUserId();

            if (supplierId == null)
                return Forbid();

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            if (existing.SupplierId != supplierId.Value)
                return Forbid();

            if (existing.Status != "PendingReview")
            {
                return Conflict(new
                {
                    message =
                        "Only pending quotations can be deleted."
                });
            }

            try
            {
                var deleted = await _service.DeleteAsync(id);

                return deleted
                    ? NoContent()
                    : Conflict(new
                    {
                        message =
                            "Quotation could not be deleted."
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

        // UPDATE QUOTATION STATUS - OFFICER ONLY

        [HttpPatch("{id:int}/status")]
        [Authorize(
            AuthenticationSchemes = "OfficerBearer",
            Roles = "Officer")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateSupplierQuotationStatusDto dto)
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
                    message = "Quotation not found."
                });
            }

            // ALLOW SAFE SYNCHRONIZATION RETRIES

            if (existing.Status == dto.Status)
            {
                return Ok(new
                {
                    message =
                        "Quotation status is already up to date.",
                    quotationId = id,
                    status = existing.Status
                });
            }

            if (existing.Status != "PendingReview")
            {
                return Conflict(new
                {
                    message =
                        "Only pending quotations can be reviewed."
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
                        "Quotation status could not be updated."
                });
            }

            return Ok(new
            {
                message =
                    "Quotation status updated successfully.",
                quotationId = id,
                status = dto.Status
            });
        }
    }
}
