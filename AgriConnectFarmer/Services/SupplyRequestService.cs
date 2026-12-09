
using AgriConnectFarmer.Data;
using AgriConnectFarmer.DTOs;
using AgriConnectFarmer.IServices;
using AgriConnectFarmer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AgriConnectFarmer.Services
{
    public class SupplyRequestService : ISupplyRequestService
    {
        private readonly FarmerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SupplyRequestService(
            FarmerDbContext context,
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        // MAP SUPPLY REQUEST RESPONSE

        private static SupplyRequestResponseDto MapToDto(
            SupplyRequest request)
        {
            return new SupplyRequestResponseDto
            {
                SupplyRequestId = request.SupplyRequestId,
                FarmerId = request.FarmerId,
                SupplyName = request.SupplyName,
                Quantity = request.Quantity,
                Description = request.Description,
                Status = request.Status,
                RequestedAt = request.RequestedAt,
                ConfirmedQuotationId =
                    request.ConfirmedQuotationId,
                ConfirmedAt = request.ConfirmedAt
            };
        }

        // GET CURRENT FARMER AUTHORIZATION

        private AuthenticationHeaderValue GetAuthorization()
        {
            var authorization = _httpContextAccessor
                .HttpContext?
                .Request.Headers["Authorization"]
                .ToString();

            if (string.IsNullOrWhiteSpace(authorization) ||
                !AuthenticationHeaderValue.TryParse(
                    authorization, out var authHeader) ||
                authHeader == null ||
                !string.Equals(
                    authHeader.Scheme,
                    "Bearer",
                    StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                throw new InvalidOperationException(
                    "Farmer authentication is required.");
            }

            return authHeader;
        }

        // HANDLE SUPPLIER API RESPONSE

        private static void ValidateApiResponse(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                throw new InvalidOperationException(
                    "Quotation confirmation conflicts with the current order state.");
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new ArgumentException(
                    "Invalid quotation confirmation request.");
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new KeyNotFoundException(
                    "Supplier order or quotation not found.");
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized ||
                response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException(
                    "Supplier API authorization failed.");
            }

            throw new HttpRequestException(
                "Supplier API is currently unavailable.");
        }

        // GET OWNED SUPPLY REQUEST

        private async Task<SupplyRequest> GetOwnedRequestAsync(
            int id,
            int farmerId)
        {
            if (id <= 0 || farmerId <= 0)
            {
                throw new ArgumentException(
                    "Invalid supply request or farmer ID.");
            }

            var request = await _context.SupplyRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.SupplyRequestId == id);

            if (request == null)
            {
                throw new KeyNotFoundException(
                    "Supply request not found.");
            }

            if (request.FarmerId != farmerId)
            {
                throw new UnauthorizedAccessException(
                    "Supply request does not belong to this farmer.");
            }

            return request;
        }

        // GET ALL SUPPLY REQUESTS

        public async Task<IEnumerable<SupplyRequestResponseDto>>
            GetAllAsync()
        {
            var requests = await _context.SupplyRequests
                .AsNoTracking()
                .ToListAsync();

            return requests.Select(MapToDto);
        }

        // GET SUPPLY REQUEST BY ID

        public async Task<SupplyRequestResponseDto?>
            GetByIdAsync(int id)
        {
            var request = await _context.SupplyRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.SupplyRequestId == id);

            return request == null
                ? null
                : MapToDto(request);
        }

        // CREATE SUPPLY REQUEST

        public async Task<SupplyRequestResponseDto> CreateAsync(
            CreateSupplyRequestDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.FarmerId == dto.FarmerId);

            if (!farmerExists)
            {
                throw new KeyNotFoundException(
                    "Farmer not found.");
            }

            var request = new SupplyRequest
            {
                FarmerId = dto.FarmerId,
                SupplyName = dto.SupplyName,
                Quantity = dto.Quantity,
                Description = dto.Description,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            _context.SupplyRequests.Add(request);

            await _context.SaveChangesAsync();

            return MapToDto(request);
        }

        // UPDATE PENDING SUPPLY REQUEST

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplyRequestDto dto)
        {
            var request =
                await _context.SupplyRequests.FindAsync(id);

            if (request == null)
                return false;

            if (request.Status != "Pending")
                return false;

            request.SupplyName = dto.SupplyName;
            request.Quantity = dto.Quantity;
            request.Description = dto.Description;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE PENDING SUPPLY REQUEST

        public async Task<bool> DeleteAsync(int id)
        {
            var request =
                await _context.SupplyRequests.FindAsync(id);

            if (request == null)
                return false;

            if (request.Status != "Pending")
                return false;

            _context.SupplyRequests.Remove(request);

            await _context.SaveChangesAsync();

            return true;
        }

        // OFFICER APPROVAL OR REJECTION

        public async Task<bool> UpdateStatusAsync(
            int id,
            string status)
        {
            var request =
                await _context.SupplyRequests.FindAsync(id);

            if (request == null)
                return false;

            if (status != "Approved" &&
                status != "Rejected")
                return false;

            if (request.Status == status)
                return true;

            if (request.Status != "Pending")
                return false;

            request.Status = status;

            await _context.SaveChangesAsync();

            return true;
        }

        // APPLY VERIFIED SUPPLIER ORDER DETAILS

        private async Task<SupplyRequestSynchronizationResponseDto>
            ApplyOrderDetailsAsync(
                SupplyRequest request,
                SupplierOrderResponseDto order)
        {
            if (order.SupplierOrderId <= 0 ||
                order.QuotationId <= 0 ||
                order.FarmerId != request.FarmerId ||
                order.SupplyRequestId !=
                    request.SupplyRequestId ||
                order.OrderDate == default)
            {
                throw new InvalidOperationException(
                    "Supplier order does not match the supply request.");
            }

            if (request.ConfirmedQuotationId.HasValue &&
                request.ConfirmedQuotationId.Value !=
                    order.QuotationId)
            {
                throw new InvalidOperationException(
                    "A different quotation has already been confirmed.");
            }

            if (request.Status != "Approved" &&
                request.Status != "Confirmed" &&
                request.Status != "Completed")
            {
                throw new InvalidOperationException(
                    "Supply request is not eligible for confirmation.");
            }

            if (order.DeliveryStatus != "Pending" &&
                order.DeliveryStatus != "Processing" &&
                order.DeliveryStatus != "Shipped" &&
                order.DeliveryStatus != "Delivered")
            {
                throw new InvalidOperationException(
                    "Invalid supplier delivery status.");
            }

            if (order.DeliveryStatus == "Delivered" &&
                !order.DeliveredAt.HasValue)
            {
                throw new InvalidOperationException(
                    "Delivery completion timestamp is missing.");
            }

            var newStatus =
                order.DeliveryStatus == "Delivered"
                    ? "Completed"
                    : "Confirmed";

            DateTime confirmedAt = order.OrderDate;

            // ATOMIC UPDATE WITH STATUS VALIDATION

            await _context.SupplyRequests
                .Where(r =>
                    r.SupplyRequestId ==
                        request.SupplyRequestId &&
                    r.FarmerId == request.FarmerId &&
                    (r.Status == "Approved" ||
                     r.Status == "Confirmed" ||
                     r.Status == "Completed") &&
                    (r.ConfirmedQuotationId == null ||
                     r.ConfirmedQuotationId ==
                        order.QuotationId))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        r => r.ConfirmedQuotationId,
                        (int?)order.QuotationId)
                    .SetProperty(
                        r => r.ConfirmedAt,
                        r => r.ConfirmedAt ??
                            confirmedAt)
                    .SetProperty(
                        r => r.Status,
                        r => r.Status == "Completed"
                            ? "Completed"
                            : newStatus));

            // VERIFY SAVED DATABASE STATE

            var updated = await _context.SupplyRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.SupplyRequestId ==
                        request.SupplyRequestId);

            if (updated == null ||
                updated.FarmerId != request.FarmerId ||
                updated.ConfirmedQuotationId !=
                    order.QuotationId ||
                !updated.ConfirmedAt.HasValue ||
                (updated.Status != "Confirmed" &&
                 updated.Status != "Completed"))
            {
                throw new InvalidOperationException(
                    "Supply request synchronization failed.");
            }

            return new SupplyRequestSynchronizationResponseDto
            {
                SupplyRequestId = updated.SupplyRequestId,
                SupplierOrderId = order.SupplierOrderId,
                QuotationId = order.QuotationId,
                Status = updated.Status,
                DeliveryStatus = order.DeliveryStatus,
                ConfirmedAt = updated.ConfirmedAt,
                DeliveredAt = order.DeliveredAt
            };
        }

        // FARMER CONFIRMS SUPPLIER QUOTATION

        public async Task<SupplyRequestSynchronizationResponseDto>
            ConfirmQuotationAsync(
                int id,
                int farmerId,
                ConfirmQuotationDto dto)
        {
            if (dto.QuotationId <= 0)
            {
                throw new ArgumentException(
                    "Invalid quotation ID.");
            }

            var request =
                await GetOwnedRequestAsync(id, farmerId);

            if (request.Status != "Approved" &&
                request.Status != "Confirmed" &&
                request.Status != "Completed")
            {
                throw new InvalidOperationException(
                    "Supply request must be approved first.");
            }

            if (request.ConfirmedQuotationId.HasValue &&
                request.ConfirmedQuotationId.Value !=
                    dto.QuotationId)
            {
                throw new InvalidOperationException(
                    "A different quotation has already been confirmed.");
            }

            var client =
                _httpClientFactory.CreateClient("SupplierApi");

            // VERIFY QUOTATION BELONGS TO THIS REQUEST
            // This endpoint must be added to Supplier API.

            using var verifyRequest = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/SupplierQuotations/farmer/{dto.QuotationId}");

            verifyRequest.Headers.Authorization =
                GetAuthorization();

            using var verifyResponse =
                await client.SendAsync(verifyRequest);

            ValidateApiResponse(verifyResponse);

            var quotation = await verifyResponse.Content
                .ReadFromJsonAsync<QuotationVerificationDto>();

            if (quotation == null ||
                quotation.QuotationId != dto.QuotationId ||
                quotation.SupplyRequestId != id ||
                quotation.Status != "Approved")
            {
                throw new InvalidOperationException(
                    "Quotation does not match this approved supply request.");
            }

            // CONFIRM QUOTATION THROUGH SUPPLIER API

            using var apiRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "api/SupplierOrders/confirm");

            apiRequest.Headers.Authorization =
                GetAuthorization();

            apiRequest.Content = JsonContent.Create(new
            {
                quotationId = dto.QuotationId
            });

            using var response =
                await client.SendAsync(apiRequest);

            ValidateApiResponse(response);

            var order = await response.Content
                .ReadFromJsonAsync<SupplierOrderResponseDto>();

            if (order == null ||
                order.QuotationId != dto.QuotationId)
            {
                throw new InvalidOperationException(
                    "Invalid supplier order response.");
            }

            return await ApplyOrderDetailsAsync(
                request, order);
        }

        // SYNCHRONIZE EXISTING SUPPLIER ORDER

        public async Task<SupplyRequestSynchronizationResponseDto>
            SynchronizeOrderStatusAsync(
                int id,
                int farmerId)
        {
            var request =
                await GetOwnedRequestAsync(id, farmerId);

            if (request.Status != "Approved" &&
                request.Status != "Confirmed" &&
                request.Status != "Completed")
            {
                throw new InvalidOperationException(
                    "Supply request is not eligible for synchronization.");
            }

            var client =
                _httpClientFactory.CreateClient("SupplierApi");

            using var apiRequest = new HttpRequestMessage(
                HttpMethod.Get,
                "api/SupplierOrders/farmer");

            apiRequest.Headers.Authorization =
                GetAuthorization();

            using var response =
                await client.SendAsync(apiRequest);

            ValidateApiResponse(response);

            var orders = await response.Content
                .ReadFromJsonAsync<
                    List<SupplierOrderResponseDto>>();

            if (orders == null)
            {
                throw new InvalidOperationException(
                    "Invalid supplier order response.");
            }

            var matchingOrders = orders
                .Where(o =>
                    o.FarmerId == farmerId &&
                    o.SupplyRequestId == id)
                .ToList();

            if (matchingOrders.Count == 0)
            {
                throw new KeyNotFoundException(
                    "No confirmed supplier order found.");
            }

            if (matchingOrders.Count > 1)
            {
                throw new InvalidOperationException(
                    "Multiple orders found for this supply request.");
            }

            return await ApplyOrderDetailsAsync(
                request,
                matchingOrders[0]);
        }

        // INTERNAL QUOTATION VERIFICATION RESPONSE

        private sealed class QuotationVerificationDto
        {
            public QuotationVerificationDto()
            {
            }

            public int QuotationId { get; set; }

            public int SupplyRequestId { get; set; }

            public string Status { get; set; } =
                string.Empty;
        }
    }
}
