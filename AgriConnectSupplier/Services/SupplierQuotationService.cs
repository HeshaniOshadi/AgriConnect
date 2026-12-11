using Microsoft.Data.SqlClient;
using AgriConnectSupplier.Data;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AgriConnectSupplier.Services
{
    public class SupplierQuotationService : ISupplierQuotationService
    {
        private readonly SupplierDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SupplierQuotationService(
            SupplierDbContext db,
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        // MAP QUOTATION RESPONSE

        private static SupplierQuotationResponseDto Map(
            SupplierQuotation q) => new()
        {
            QuotationId = q.QuotationId,
            SupplierId = q.SupplierId,
            SupplyRequestId = q.SupplyRequestId,
            SupplyProductId = q.SupplyProductId,
            Price = q.Price,
            AvailableQuantity = q.AvailableQuantity,
            EstimatedDeliveryDate = q.EstimatedDeliveryDate,
            Status = q.Status,
            CreatedAt = q.CreatedAt
        };

        // VALIDATE APPROVED FARMER SUPPLY REQUEST

        private async Task<FarmerSupplyRequestResponseDto>
            ValidateSupplyRequestAsync(int requestId)
        {
            if (requestId <= 0)
            {
                throw new ArgumentException(
                    "Invalid supply request ID.");
            }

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
                    "Supplier authentication is required.");
            }

            var client =
                _httpClientFactory.CreateClient("FarmerApi");

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "api/SupplyRequests/approved");

            request.Headers.Authorization = authHeader;

            List<FarmerSupplyRequestResponseDto>? requests;

            try
            {
                using var response =
                    await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(
                        "Unable to verify supply request through Farmer API.");
                }

                requests = await response.Content
                    .ReadFromJsonAsync<
                        List<FarmerSupplyRequestResponseDto>>();
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException(
                    "Farmer API is unavailable.");
            }
            catch (TaskCanceledException)
            {
                throw new InvalidOperationException(
                    "Farmer API request timed out.");
            }
            catch (System.Text.Json.JsonException)
            {
                throw new InvalidOperationException(
                    "Invalid response from Farmer API.");
            }

            var supplyRequest = requests?.FirstOrDefault(
                r => r.SupplyRequestId == requestId &&
                     r.Status == "Approved");

            if (supplyRequest == null)
            {
                throw new InvalidOperationException(
                    "Supply request does not exist or is not approved.");
            }

            return supplyRequest;
        }

        // VALIDATE PRODUCT AND STOCK

        private async Task<SupplyProduct> ValidateProductAsync(
            int supplierId,
            int productId,
            decimal quantity)
        {
            var product = await _db.SupplyProducts
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.SupplyProductId == productId);

            if (product == null)
            {
                throw new ArgumentException(
                    "Supply product not found.");
            }

            if (product.SupplierId != supplierId)
            {
                throw new ArgumentException(
                    "Product does not belong to this supplier.");
            }

            if (!product.IsAvailable)
            {
                throw new InvalidOperationException(
                    "Supply product is not available.");
            }

            if (quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            if (quantity > product.StockQuantity)
            {
                throw new InvalidOperationException(
                    "Insufficient product stock.");
            }

            return product;
        }

        // VALIDATE REQUESTED PRODUCT AND QUANTITY

        private static void ValidateRequestMatch(
            FarmerSupplyRequestResponseDto request,
            SupplyProduct product,
            decimal quantity)
        {
            bool productMatches = string.Equals(
                request.SupplyName.Trim(),
                product.ProductName.Trim(),
                StringComparison.OrdinalIgnoreCase);

            if (!productMatches)
            {
                throw new InvalidOperationException(
                    "Supply product does not match the farmer's request.");
            }

            if (quantity != request.Quantity)
            {
                throw new InvalidOperationException(
                    "Quotation quantity must match the requested quantity.");
            }
        }

        // GET ALL QUOTATIONS

        public async Task<IEnumerable<SupplierQuotationResponseDto>>
            GetAllAsync()
        {
            var quotations = await _db.SupplierQuotations
                .AsNoTracking()
                .ToListAsync();

            return quotations.Select(Map);
        }

        // GET QUOTATION BY ID

        public async Task<SupplierQuotationResponseDto?>
            GetByIdAsync(int id)
        {
            var quotation = await _db.SupplierQuotations
                .AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.QuotationId == id);

            return quotation == null
                ? null
                : Map(quotation);
        }

        // CREATE QUOTATION

        public async Task<SupplierQuotationResponseDto> CreateAsync(
            CreateSupplierQuotationDto dto)
        {
            // VALIDATE SUPPLIER

            if (!await _db.Suppliers.AnyAsync(
                s => s.SupplierId == dto.SupplierId))
            {
                throw new ArgumentException(
                    "Supplier not found.");
            }

            if (dto.SupplyRequestId <= 0)
            {
                throw new ArgumentException(
                    "Invalid supply request ID.");
            }

            // VALIDATE PRICE

            if (dto.Price <= 0)
            {
                throw new ArgumentException(
                    "Price must be greater than zero.");
            }

            // VALIDATE FUTURE DELIVERY DATE

            if (dto.EstimatedDeliveryDate <= DateTime.UtcNow)
            {
                throw new ArgumentException(
                    "Estimated delivery must be in the future.");
            }

            // PREVENT DUPLICATE QUOTATIONS

            bool quotationExists =
                await _db.SupplierQuotations.AnyAsync(q =>
                    q.SupplierId == dto.SupplierId &&
                    q.SupplyRequestId == dto.SupplyRequestId);

            if (quotationExists)
            {
                throw new InvalidOperationException(
                    "You have already submitted a quotation for this supply request.");
            }

            // VALIDATE PRODUCT AND STOCK

            var product = await ValidateProductAsync(
                dto.SupplierId,
                dto.SupplyProductId,
                dto.AvailableQuantity);

            // VALIDATE APPROVED FARMER REQUEST

            var supplyRequest =
                await ValidateSupplyRequestAsync(
                    dto.SupplyRequestId);

            // VALIDATE PRODUCT AND REQUEST QUANTITY

            ValidateRequestMatch(
                supplyRequest,
                product,
                dto.AvailableQuantity);

            // CREATE QUOTATION

            var quotation = new SupplierQuotation
            {
                SupplierId = dto.SupplierId,
                SupplyRequestId = dto.SupplyRequestId,
                SupplyProductId = dto.SupplyProductId,
                Price = dto.Price,
                AvailableQuantity = dto.AvailableQuantity,
                EstimatedDeliveryDate =
                    dto.EstimatedDeliveryDate,
                Status = "PendingReview",
                CreatedAt = DateTime.UtcNow
            };

            _db.SupplierQuotations.Add(quotation);

try
{
    await _db.SaveChangesAsync();
}
catch (DbUpdateException ex) when (
    ex.InnerException is SqlException sqlEx &&
    (sqlEx.Number == 2601 || sqlEx.Number == 2627))
{
    _db.Entry(quotation).State = EntityState.Detached;

    throw new InvalidOperationException(
        "You have already submitted a quotation for this supply request.");
}

return Map(quotation);
        }
        // UPDATE QUOTATION

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplierQuotationDto dto)
        {
            var quotation =
                await _db.SupplierQuotations.FindAsync(id);

            if (quotation == null ||
                quotation.Status != "PendingReview")
            {
                return false;
            }

            if (!quotation.SupplyProductId.HasValue)
            {
                throw new InvalidOperationException(
                    "Quotation is not linked to a supply product.");
            }

            if (dto.Price <= 0)
            {
                throw new ArgumentException(
                    "Price must be greater than zero.");
            }

            if (dto.EstimatedDeliveryDate <= DateTime.UtcNow)
            {
                throw new ArgumentException(
                    "Estimated delivery must be in the future.");
            }

            // VALIDATE PRODUCT AND STOCK

            var product = await ValidateProductAsync(
                quotation.SupplierId,
                quotation.SupplyProductId.Value,
                dto.AvailableQuantity);

            // REVALIDATE FARMER REQUEST

            var supplyRequest =
                await ValidateSupplyRequestAsync(
                    quotation.SupplyRequestId);

            ValidateRequestMatch(
                supplyRequest,
                product,
                dto.AvailableQuantity);

            quotation.Price = dto.Price;

            quotation.AvailableQuantity =
                dto.AvailableQuantity;

            quotation.EstimatedDeliveryDate =
                dto.EstimatedDeliveryDate;

            await _db.SaveChangesAsync();

            return true;
        }

        // OFFICER APPROVAL SYNCHRONIZATION

        public async Task<bool> UpdateStatusAsync(
            int id,
            string status)
        {
            if (status != "Approved" &&
                status != "Rejected")
            {
                return false;
            }

            var quotation =
                await _db.SupplierQuotations.FindAsync(id);

            if (quotation == null)
            {
                return false;
            }

            // ALLOW SAFE SYNCHRONIZATION RETRIES

            if (quotation.Status == status)
            {
                return true;
            }

            // PREVENT CHANGING FINALIZED QUOTATIONS

            if (quotation.Status != "PendingReview")
            {
                return false;
            }

            quotation.Status = status;

            await _db.SaveChangesAsync();

            return true;
        }

        // DELETE QUOTATION

        public async Task<bool> DeleteAsync(int id)
        {
            var quotation =
                await _db.SupplierQuotations.FindAsync(id);

            if (quotation == null ||
                quotation.Status != "PendingReview")
            {
                return false;
            }

            if (await _db.SupplierOrders.AnyAsync(
                o => o.QuotationId == id))
            {
                throw new InvalidOperationException(
                    "Quotation is referenced by an order.");
            }

            _db.SupplierQuotations.Remove(quotation);

            await _db.SaveChangesAsync();

            return true;
        }
    }
}
