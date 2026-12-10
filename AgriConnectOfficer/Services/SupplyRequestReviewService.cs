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
    public class SupplyRequestReviewService : ISupplyRequestReviewService
    {
        private readonly OfficerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SupplyRequestReviewService(
            OfficerDbContext context,
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private static SupplyRequestReviewResponseDto Map(
            SupplyRequestReview r)
        {
            return new SupplyRequestReviewResponseDto
            {
                ReviewId = r.ReviewId,
                SupplyRequestId = r.SupplyRequestId,
                OfficerId = r.OfficerId,
                Status = r.Status,
                Remarks = r.Remarks,
                ReviewedAt = r.ReviewedAt
            };
        }

        // SEND STATUS UPDATE TO FARMER API

        private async Task UpdateFarmerRequestStatusAsync(
            int supplyRequestId,
            string status)
        {
            if (status != "Approved" && status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            var authorizationHeader =
                _httpContextAccessor.HttpContext?
                    .Request.Headers.Authorization.ToString();

            if (string.IsNullOrWhiteSpace(authorizationHeader) ||
                !authorizationHeader.StartsWith(
                    "Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Officer authentication token is missing.");
            }

            var token = authorizationHeader.Substring(7).Trim();

            var client =
                _httpClientFactory.CreateClient("FarmerApi");

            using var request = new HttpRequestMessage(
                HttpMethod.Patch,
                $"api/SupplyRequests/{supplyRequestId}/status");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Content = JsonContent.Create(new
            {
                status = status
            });

            using var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Farmer API status update failed. " +
                    $"HTTP {(int)response.StatusCode}.");
            }
        }

        // GET ALL REVIEWS

        public async Task<IEnumerable<SupplyRequestReviewResponseDto>>
            GetAllAsync()
        {
            var reviews = await _context.SupplyRequestReviews
                .AsNoTracking()
                .OrderByDescending(r => r.ReviewedAt)
                .ToListAsync();

            return reviews.Select(Map);
        }

        // GET REVIEW BY ID

        public async Task<SupplyRequestReviewResponseDto?> GetByIdAsync(
            int id)
        {
            var review = await _context.SupplyRequestReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReviewId == id);

            return review == null ? null : Map(review);
        }

        // CREATE SUPPLY REQUEST REVIEW

        public async Task<SupplyRequestReviewResponseDto> CreateAsync(
            CreateSupplyRequestReviewDto dto)
        {
            var officer =
                await _context.Officers.FindAsync(dto.OfficerId);

            if (officer == null || !officer.IsActive)
            {
                throw new InvalidOperationException(
                    "Officer does not exist or is inactive.");
            }

            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            // PREVENT DUPLICATE REVIEWS

            var existingReview =
                await _context.SupplyRequestReviews
                    .AnyAsync(r =>
                        r.SupplyRequestId == dto.SupplyRequestId);

            if (existingReview)
            {
                throw new InvalidOperationException(
                    "This supply request has already been reviewed.");
            }

            // SYNCHRONIZE FARMER API

            await UpdateFarmerRequestStatusAsync(
                dto.SupplyRequestId,
                dto.Status);

            // SAVE OFFICER REVIEW

            var review = new SupplyRequestReview
            {
                SupplyRequestId = dto.SupplyRequestId,
                OfficerId = dto.OfficerId,
                Status = dto.Status,
                Remarks = dto.Remarks,
                ReviewedAt = DateTime.UtcNow
            };

            _context.SupplyRequestReviews.Add(review);

            await _context.SaveChangesAsync();

            return Map(review);
        }

        // UPDATE SUPPLY REQUEST REVIEW

        public async Task<bool> UpdateAsync(
            int id,
            UpdateSupplyRequestReviewDto dto)
        {
            var review =
                await _context.SupplyRequestReviews.FindAsync(id);

            if (review == null)
                return false;

            var officer =
                await _context.Officers.FindAsync(review.OfficerId);

            if (officer == null || !officer.IsActive)
            {
                throw new InvalidOperationException(
                    "Officer does not exist or is inactive.");
            }

            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                throw new InvalidOperationException(
                    "Review status must be Approved or Rejected.");
            }

            // PREVENT CHANGING FINALIZED DECISIONS

            if ((review.Status == "Approved" ||
                 review.Status == "Rejected") &&
                 review.Status != dto.Status)
            {
                throw new InvalidOperationException(
                    "A finalized review decision cannot be changed.");
            }

            // ALWAYS SYNCHRONIZE WITH FARMER API

            await UpdateFarmerRequestStatusAsync(
                review.SupplyRequestId,
                dto.Status);

            review.Status = dto.Status;
            review.Remarks = dto.Remarks;
            review.ReviewedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE REVIEW

        public async Task<bool> DeleteAsync(int id)
        {
            var review =
                await _context.SupplyRequestReviews.FindAsync(id);

            if (review == null)
                return false;

            // PROTECT FINALIZED REVIEW RECORDS

            if (review.Status == "Approved" ||
                review.Status == "Rejected")
            {
                throw new InvalidOperationException(
                    "A finalized review cannot be deleted.");
            }

            _context.SupplyRequestReviews.Remove(review);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
