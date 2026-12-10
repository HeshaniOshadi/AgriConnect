using System.Net.Http.Headers;
using System.Net.Http.Json;
using AgriConnectOfficer.Data;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using AgriConnectOfficer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectOfficer.Services
{
    public class QuotationReviewService : IQuotationReviewService
    {
        private readonly OfficerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public QuotationReviewService(
            OfficerDbContext context,
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        // MAP QUOTATION REVIEW

        private static QuotationReviewResponseDto Map(
            QuotationReview r)
        {
            return new QuotationReviewResponseDto
            {
                QuotationReviewId = r.QuotationReviewId,
                QuotationId = r.QuotationId,
                OfficerId = r.OfficerId,
                Status = r.Status,
                Remarks = r.Remarks,
                ReviewedAt = r.ReviewedAt
            };
        }

        // SEND STATUS UPDATE TO SUPPLIER API

        private async Task UpdateSupplierQuotationStatusAsync(
            int quotationId,
            string status)
        {
            if (status != "Approved" &&
                status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            var authorizationHeader =
                _httpContextAccessor.HttpContext?
                    .Request.Headers.Authorization.ToString();

            if (string.IsNullOrWhiteSpace(authorizationHeader) ||
                !authorizationHeader.StartsWith(
                    "Bearer ",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Officer authentication token is missing.");
            }

            var token =
                authorizationHeader.Substring(7).Trim();

            var client =
                _httpClientFactory.CreateClient("SupplierApi");

            using var request = new HttpRequestMessage(
                HttpMethod.Patch,
                $"api/SupplierQuotations/{quotationId}/status");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Content = JsonContent.Create(new
            {
                status = status
            });

            using var response =
                await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Supplier API status update failed. " +
                    $"HTTP {(int)response.StatusCode}.");
            }
        }

        // GET ALL QUOTATION REVIEWS

        public async Task<IEnumerable<QuotationReviewResponseDto>>
            GetAllAsync()
        {
            var reviews = await _context.QuotationReviews
                .AsNoTracking()
                .OrderByDescending(r => r.ReviewedAt)
                .ToListAsync();

            return reviews.Select(Map);
        }

        // GET QUOTATION REVIEW BY ID

        public async Task<QuotationReviewResponseDto?>
            GetByIdAsync(int id)
        {
            var review = await _context.QuotationReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    r => r.QuotationReviewId == id);

            return review == null
                ? null
                : Map(review);
        }

        // CREATE QUOTATION REVIEW

        public async Task<QuotationReviewResponseDto> CreateAsync(
            CreateQuotationReviewDto dto)
        {
            // VALIDATE OFFICER

            var officer =
                await _context.Officers.FindAsync(dto.OfficerId);

            if (officer == null || !officer.IsActive)
            {
                throw new InvalidOperationException(
                    "Officer does not exist or is inactive.");
            }

            // VALIDATE STATUS

            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            // PREVENT DUPLICATE REVIEWS

            var existingReview =
                await _context.QuotationReviews.AnyAsync(
                    r => r.QuotationId == dto.QuotationId);

            if (existingReview)
            {
                throw new InvalidOperationException(
                    "This quotation has already been reviewed.");
            }

            // SYNCHRONIZE SUPPLIER API

            await UpdateSupplierQuotationStatusAsync(
                dto.QuotationId,
                dto.Status);

            // SAVE OFFICER REVIEW

            var review = new QuotationReview
            {
                QuotationId = dto.QuotationId,
                OfficerId = dto.OfficerId,
                Status = dto.Status,
                Remarks = dto.Remarks,
                ReviewedAt = DateTime.UtcNow
            };

            _context.QuotationReviews.Add(review);

            await _context.SaveChangesAsync();

            return Map(review);
        }

        // UPDATE QUOTATION REVIEW

        public async Task<bool> UpdateAsync(
            int id,
            UpdateQuotationReviewDto dto)
        {
            var review =
                await _context.QuotationReviews.FindAsync(id);

            if (review == null)
            {
                return false;
            }

            // VALIDATE OFFICER

            var officer =
                await _context.Officers.FindAsync(
                    review.OfficerId);

            if (officer == null || !officer.IsActive)
            {
                throw new InvalidOperationException(
                    "Officer does not exist or is inactive.");
            }

            // VALIDATE STATUS

            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            // PROTECT FINALIZED DECISIONS

            if ((review.Status == "Approved" ||
                 review.Status == "Rejected") &&
                 review.Status != dto.Status)
            {
                throw new InvalidOperationException(
                    "A finalized review decision cannot be changed.");
            }

            // ALWAYS SYNCHRONIZE WITH SUPPLIER API

            await UpdateSupplierQuotationStatusAsync(
                review.QuotationId,
                dto.Status);

            review.Status = dto.Status;
            review.Remarks = dto.Remarks;
            review.ReviewedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE QUOTATION REVIEW

        public async Task<bool> DeleteAsync(int id)
        {
            var review =
                await _context.QuotationReviews.FindAsync(id);

            if (review == null)
            {
                return false;
            }

            // PROTECT FINALIZED REVIEWS

            if (review.Status == "Approved" ||
                review.Status == "Rejected")
            {
                throw new InvalidOperationException(
                    "A finalized quotation review cannot be deleted.");
            }

            _context.QuotationReviews.Remove(review);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
