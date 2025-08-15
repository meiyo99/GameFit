using GameFit.Data;
using GameFit.DTO;
using GameFit.Interfaces;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Services
{
    public class ReviewService : IReviewService
    {
        private readonly GameFitDbContext _context;
        private readonly IGameService _gameService;

        public ReviewService(GameFitDbContext context, IGameService gameService)
        {
            _context = context;
            _gameService = gameService;
        }

        public async Task<IEnumerable<ReviewDto>> GetAllReviewsAsync()
        {
            return await _context.Reviews
                .Include(r => r.Member)
                .Include(r => r.Game)
                .Where(r => r.IsModerated)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    MemberId = r.MemberId,
                    MemberName = r.Member.Name,
                    GameId = r.GameId,
                    GameTitle = r.Game.Title,
                    Rating = r.Rating,
                    ReviewText = r.ReviewText,
                    DateWritten = r.DateWritten,
                    IsModerated = r.IsModerated
                })
                .ToListAsync();
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.Member)
                .Include(r => r.Game)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return null;

            return new ReviewDto
            {
                Id = review.Id,
                MemberId = review.MemberId,
                MemberName = review.Member.Name,
                GameId = review.GameId,
                GameTitle = review.Game.Title,
                Rating = review.Rating,
                ReviewText = review.ReviewText,
                DateWritten = review.DateWritten,
                IsModerated = review.IsModerated
            };
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByGameAsync(int gameId)
        {
            return await _context.Reviews
                .Include(r => r.Member)
                .Include(r => r.Game)
                .Where(r => r.GameId == gameId && r.IsModerated)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    MemberId = r.MemberId,
                    MemberName = r.Member.Name,
                    GameId = r.GameId,
                    GameTitle = r.Game.Title,
                    Rating = r.Rating,
                    ReviewText = r.ReviewText,
                    DateWritten = r.DateWritten,
                    IsModerated = r.IsModerated
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByMemberAsync(string memberId)
        {
            return await _context.Reviews
                .Include(r => r.Member)
                .Include(r => r.Game)
                .Where(r => r.MemberId == memberId)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    MemberId = r.MemberId,
                    MemberName = r.Member.Name,
                    GameId = r.GameId,
                    GameTitle = r.Game.Title,
                    Rating = r.Rating,
                    ReviewText = r.ReviewText,
                    DateWritten = r.DateWritten,
                    IsModerated = r.IsModerated
                })
                .ToListAsync();
        }

        public async Task<ReviewDto> CreateReviewAsync(string memberId, ReviewCreateDto reviewDto)
        {
            var canReview = await CanMemberReviewGameAsync(memberId, reviewDto.GameId);
            if (!canReview)
            {
                throw new InvalidOperationException("Member has already reviewed this game or game does not exist.");
            }

            var review = new Review
            {
                MemberId = memberId,
                GameId = reviewDto.GameId,
                Rating = reviewDto.Rating,
                ReviewText = reviewDto.ReviewText,
                DateWritten = DateTime.UtcNow,
                IsModerated = true
            };

            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();
            return await GetReviewByIdAsync(review.Id) ?? throw new InvalidOperationException("Failed to create review");
        }

        public async Task<bool> UpdateReviewAsync(int id, string memberId, ReviewUpdateDto reviewDto)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.MemberId == memberId);
            if (review == null) return false;

            review.Rating = reviewDto.Rating;
            review.ReviewText = reviewDto.ReviewText;
            review.IsModerated = false;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteReviewAsync(int id, string memberId)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.MemberId == memberId);
            if (review == null) return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            await _gameService.UpdateGameRatingAsync(review.GameId);
            return true;
        }

        public async Task<bool> ModerateReviewAsync(int id, bool isModerated)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;

            review.IsModerated = isModerated;
            await _context.SaveChangesAsync();

            if (isModerated)
            {
                await _gameService.UpdateGameRatingAsync(review.GameId);
            }

            return true;
        }

        public async Task<IEnumerable<ReviewDto>> GetUnmoderatedReviewsAsync()
        {
            return await _context.Reviews
                .Include(r => r.Member)
                .Include(r => r.Game)
                .Where(r => !r.IsModerated)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    MemberId = r.MemberId,
                    MemberName = r.Member.Name,
                    GameId = r.GameId,
                    GameTitle = r.Game.Title,
                    Rating = r.Rating,
                    ReviewText = r.ReviewText,
                    DateWritten = r.DateWritten,
                    IsModerated = r.IsModerated
                })
                .ToListAsync();
        }

        public async Task<bool> CanMemberReviewGameAsync(string memberId, int gameId)
        {
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.MemberId == memberId && r.GameId == gameId);

            var gameExists = await _context.Games.AnyAsync(g => g.Id == gameId);

            return existingReview == null && gameExists;
        }
    }
}