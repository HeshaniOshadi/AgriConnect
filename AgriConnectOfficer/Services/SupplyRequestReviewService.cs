
using AgriConnectOfficer.Data;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using AgriConnectOfficer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectOfficer.Services
{
    public class SupplyRequestReviewService : ISupplyRequestReviewService
    {
        private readonly OfficerDbContext _context;

        public SupplyRequestReviewService(OfficerDbContext context)
        {
            _context = context;
        }

        private static SupplyRequestReviewResponseDto Map(SupplyRequestReview r)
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

        public async Task<IEnumerable<SupplyRequestReviewResponseDto>> GetAllAsync()
        {
            var reviews = await _context.SupplyRequestReviews
                .AsNoTracking()
                .OrderByDescending(r => r.ReviewedAt)
                .ToListAsync();

            return reviews.Select(Map);
        }

        public async Task<SupplyRequestReviewResponseDto?> GetByIdAsync(int id)
        {
            var review = await _context.SupplyRequestReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReviewId == id);

            return review == null ? null : Map(review);
        }

        public async Task<SupplyRequestReviewResponseDto> CreateAsync(
            CreateSupplyRequestReviewDto dto)
        {
            var officer = await _context.Officers.FindAsync(dto.OfficerId);

            if (officer == null || !officer.IsActive)
                throw new InvalidOperationException(
                    "Officer does not exist or is inactive.");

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

        public async Task<bool> UpdateAsync(
            int id, UpdateSupplyRequestReviewDto dto)
        {
            var review = await _context.SupplyRequestReviews.FindAsync(id);
            if (review == null) return false;

            review.Status = dto.Status;
            review.Remarks = dto.Remarks;
            review.ReviewedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _context.SupplyRequestReviews.FindAsync(id);
            if (review == null) return false;

            _context.SupplyRequestReviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
