
using AgriConnectSupplier.Data;
using AgriConnectSupplier.DTOs;
using AgriConnectSupplier.IServices;
using AgriConnectSupplier.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AgriConnectSupplier.Services
{
    public class SupplierOrderService : ISupplierOrderService
    {
        private readonly SupplierDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SupplierOrderService(
            SupplierDbContext db,
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        // MAP ORDER RESPONSE

        private static SupplierOrderResponseDto Map(
            SupplierOrder o) => new()
        {
            SupplierOrderId = o.SupplierOrderId,
            SupplierId = o.SupplierId,
            QuotationId = o.QuotationId,
            FarmerId = o.FarmerId,
            SupplyRequestId = o.SupplyRequestId,
            DeliveryStatus = o.DeliveryStatus,
            OrderDate = o.OrderDate,
            DeliveredAt = o.DeliveredAt
        };

        // VERIFY FARMER SUPPLY REQUEST

        private async Task<FarmerSupplyRequestResponseDto>
            VerifySupplyRequestAsync(
                int farmerId,
                int supplyRequestId)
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

            var client =
                _httpClientFactory.CreateClient("FarmerApi");

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"api/SupplyRequests/{supplyRequestId}");

            request.Headers.Authorization = authHeader;

            try
            {
                using var response =
                    await client.SendAsync(request);

                if (response.StatusCode == HttpStatusCode.NotFound ||
                    response.StatusCode == HttpStatusCode.Forbidden ||
                    response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new InvalidOperationException(
                        "Supply request could not be accessed.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        "Unable to verify supply request.");
                }

                var supplyRequest = await response.Content
                    .ReadFromJsonAsync<
                        FarmerSupplyRequestResponseDto>();

                if (supplyRequest == null ||
                    supplyRequest.SupplyRequestId != supplyRequestId ||
                    supplyRequest.FarmerId != farmerId)
                {
                    throw new InvalidOperationException(
                        "Supply request does not belong to this farmer.");
                }

                return supplyRequest;
            }
            catch (System.Text.Json.JsonException)
            {
                throw new HttpRequestException(
                    "Invalid response from Farmer API.");
            }
        }

        // GET ALL ORDERS

        public async Task<IEnumerable<SupplierOrderResponseDto>>
            GetAllAsync()
        {
            var orders = await _db.SupplierOrders
                .AsNoTracking()
                .ToListAsync();

            return orders.Select(Map);
        }

        // GET ORDER BY ID

        public async Task<SupplierOrderResponseDto?>
            GetByIdAsync(int id)
        {
            var order = await _db.SupplierOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.SupplierOrderId == id);

            return order == null
                ? null
                : Map(order);
        }

        // BLOCK DIRECT ORDER CREATION

        public Task<SupplierOrderResponseDto> CreateAsync(
            CreateSupplierOrderDto dto)
        {
            throw new InvalidOperationException(
                "Orders must be created through farmer quotation confirmation.");
        }

        // FARMER QUOTATION CONFIRMATION

        public async Task<SupplierOrderResponseDto>
            ConfirmQuotationAsync(
                int farmerId,
                ConfirmQuotationDto dto)
        {
            if (farmerId <= 0)
            {
                throw new ArgumentException(
                    "Invalid farmer ID.");
            }

            if (dto.QuotationId <= 0)
            {
                throw new ArgumentException(
                    "Invalid quotation ID.");
            }

            // GET QUOTATION

            var quotation = await _db.SupplierQuotations
                .AsNoTracking()
                .FirstOrDefaultAsync(q =>
                    q.QuotationId == dto.QuotationId);

            if (quotation == null)
            {
                throw new ArgumentException(
                    "Quotation not found.");
            }

            // VERIFY FARMER REQUEST OWNERSHIP

            var supplyRequest =
                await VerifySupplyRequestAsync(
                    farmerId,
                    quotation.SupplyRequestId);

            // ALLOW SAFE CONFIRMATION RETRIES

            var existingOrder = await _db.SupplierOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.SupplyRequestId ==
                        quotation.SupplyRequestId ||
                    o.QuotationId == quotation.QuotationId);

            if (existingOrder != null)
            {
                if (existingOrder.FarmerId == farmerId &&
                    existingOrder.QuotationId ==
                        quotation.QuotationId &&
                    existingOrder.SupplyRequestId ==
                        quotation.SupplyRequestId)
                {
                    return Map(existingOrder);
                }

                throw new InvalidOperationException(
                    "An order already exists for this supply request.");
            }

            // VERIFY APPROVED REQUEST

            if (supplyRequest.Status != "Approved")
            {
                throw new InvalidOperationException(
                    "Supply request must be approved first.");
            }

            // VERIFY APPROVED QUOTATION

            if (quotation.Status != "Approved")
            {
                throw new InvalidOperationException(
                    "Quotation must be approved first.");
            }

            if (quotation.EstimatedDeliveryDate <=
                DateTime.UtcNow)
            {
                throw new InvalidOperationException(
                    "Quotation delivery date has expired.");
            }

            // VERIFY PRODUCT RELATIONSHIP

            if (!quotation.SupplyProductId.HasValue)
            {
                throw new InvalidOperationException(
                    "Quotation is not linked to a supply product.");
            }

            // VERIFY QUANTITY AND PRICE

            if (quotation.AvailableQuantity <= 0 ||
                quotation.AvailableQuantity !=
                    supplyRequest.Quantity ||
                quotation.Price <= 0)
            {
                throw new InvalidOperationException(
                    "Invalid quotation quantity or price.");
            }

            var productId =
                quotation.SupplyProductId.Value;

            var quantity =
                quotation.AvailableQuantity;

            // BEGIN DATABASE TRANSACTION

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                // CHECK LEGACY AND EXISTING ORDERS

                bool orderExists =
                    await _db.SupplierOrders.AnyAsync(o =>
                        o.SupplyRequestId ==
                            quotation.SupplyRequestId ||
                        o.QuotationId ==
                            quotation.QuotationId ||
                        _db.SupplierQuotations.Any(q =>
                            q.QuotationId == o.QuotationId &&
                            q.SupplyRequestId ==
                                quotation.SupplyRequestId));

                if (orderExists)
                {
                    throw new InvalidOperationException(
                        "An order already exists for this supply request.");
                }

                // VERIFY PRODUCT

                var product = await _db.SupplyProducts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p =>
                        p.SupplyProductId == productId &&
                        p.SupplierId == quotation.SupplierId);

                if (product == null)
                {
                    throw new InvalidOperationException(
                        "Supply product not found.");
                }

                if (!string.Equals(
                    product.ProductName.Trim(),
                    supplyRequest.SupplyName.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Product does not match the supply request.");
                }

                // ATOMIC STOCK REDUCTION

                int affectedRows = await _db.SupplyProducts
                    .Where(p =>
                        p.SupplyProductId == productId &&
                        p.SupplierId == quotation.SupplierId &&
                        p.ProductName == product.ProductName &&
                        p.IsAvailable &&
                        p.StockQuantity >= quantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(
                            p => p.StockQuantity,
                            p => p.StockQuantity - quantity)
                        .SetProperty(
                            p => p.IsAvailable,
                            p => p.StockQuantity > quantity));

                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        "Insufficient stock or product unavailable.");
                }

                // CREATE SUPPLIER ORDER

                var order = new SupplierOrder
                {
                    SupplierId = quotation.SupplierId,
                    QuotationId = quotation.QuotationId,
                    FarmerId = farmerId,
                    SupplyRequestId =
                        quotation.SupplyRequestId,
                    DeliveryStatus = "Pending",
                    OrderDate = DateTime.UtcNow
                };

                _db.SupplierOrders.Add(order);

                await _db.SaveChangesAsync();

                // COMMIT ORDER AND STOCK CHANGES

                await transaction.CommitAsync();

                return Map(order);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException sqlEx &&
                (sqlEx.Number == 2601 ||
                 sqlEx.Number == 2627))
            {
                await transaction.RollbackAsync();

                _db.ChangeTracker.Clear();

                throw new InvalidOperationException(
                    "An order already exists for this supply request.");
            }
            catch
            {
                // ROLLBACK STOCK AND ORDER CHANGES

                await transaction.RollbackAsync();

                _db.ChangeTracker.Clear();

                throw;
            }
        }

        // UPDATE DELIVERY STATUS

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplierOrderDto dto)
        {
            var order =
                await _db.SupplierOrders.FindAsync(id);

            if (order == null)
            {
                return false;
            }

            var next = dto.DeliveryStatus.Trim();

            // ALLOW SAFE RETRIES

            if (order.DeliveryStatus == next)
            {
                return true;
            }

            bool allowed =
                (order.DeliveryStatus, next) switch
                {
                    ("Pending", "Processing") => true,
                    ("Processing", "Shipped") => true,
                    ("Shipped", "Delivered") => true,
                    _ => false
                };

            if (!allowed)
            {
                throw new ArgumentException(
                    "Invalid delivery status transition.");
            }

            order.DeliveryStatus = next;

            if (next == "Delivered")
            {
                order.DeliveredAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            return true;
        }

        // PREVENT UNSAFE ORDER DELETION

        public async Task<bool> DeleteAsync(int id)
        {
            var exists = await _db.SupplierOrders
                .AnyAsync(o => o.SupplierOrderId == id);

            if (!exists)
            {
                return false;
            }

            throw new InvalidOperationException(
                "Confirmed orders cannot be deleted directly.");
        }
    }
}
