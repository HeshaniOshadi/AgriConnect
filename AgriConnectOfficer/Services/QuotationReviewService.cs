
using AgriConnectOfficer.Data;
using AgriConnectOfficer.DTOs;
using AgriConnectOfficer.IServices;
using AgriConnectOfficer.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectOfficer.Services
{
    public class QuotationReviewService : IQuotationReviewService
    {
        private readonly OfficerDbContext _context;

        public QuotationReviewService(OfficerDbContext context)
        {
            _context = context;
        }

        private static QuotationReviewResponseDto Map(QuotationReview r)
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

        public async Task<IEnumerable<QuotationReviewResponseDto>> GetAllAsync()
        {
            var reviews = await _context.QuotationReviews
                .AsNoTracking()
                .OrderByDescending(r => r.ReviewedAt)
                .ToListAsync();

            return reviews.Select(Map);
        }

        public async Task<QuotationReviewResponseDto?> GetByIdAsync(int id)
        {
            var review = await _context.QuotationReviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.QuotationReviewId == id);

            return review == null ? null : Map(review);
        }

        public async Task<QuotationReviewResponseDto> CreateAsync(
            CreateQuotationReviewDto dto)
        {
            var officer = await _context.Officers.FindAsync(dto.OfficerId);

            if (officer == null || !officer.IsActive)
                throw new InvalidOperationException(
                    "Officer does not exist or is inactive.");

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

        public async Task<bool> UpdateAsync(
            int id, UpdateQuotationReviewDto dto)
        {
            var review = await _context.QuotationReviews.FindAsync(id);
            if (review == null) return false;

            review.Status = dto.Status;
            review.Remarks = dto.Remarks;
            review.ReviewedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _context.QuotationReviews.FindAsync(id);
            if (review == null) return false;

            _context.QuotationReviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
