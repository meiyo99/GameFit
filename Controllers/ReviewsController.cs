using GameFit.Data;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;
using GameFit.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GameFit.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly GameFitDbContext _context;

        public ReviewsController(GameFitDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReviewCreateDto reviewDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields.";
                return RedirectToAction("Details", "Games", new { id = reviewDto.GameId });
            }

            try
            {
                var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(memberId))
                {
                    TempData["ErrorMessage"] = "You must be logged in to write a review.";
                    return RedirectToAction("Details", "Games", new { id = reviewDto.GameId });
                }

                var canReview = !await _context.Reviews
                    .AnyAsync(r => r.MemberId == memberId && r.GameId == reviewDto.GameId);
                
                if (!canReview)
                {
                    TempData["ErrorMessage"] = "You have already reviewed this game.";
                    return RedirectToAction("Details", "Games", new { id = reviewDto.GameId });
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
                TempData["SuccessMessage"] = "Your review has been posted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error submitting review: {ex.Message}";
            }

            return RedirectToAction("Details", "Games", new { id = reviewDto.GameId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int gameId)
        {
            try
            {
                var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(memberId))
                {
                    TempData["ErrorMessage"] = "You must be logged in to delete a review.";
                    return RedirectToAction("Details", "Games", new { id = gameId });
                }

                var review = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.Id == id && r.MemberId == memberId);
                var result = false;
                
                if (review != null)
                {
                    _context.Reviews.Remove(review);
                    await _context.SaveChangesAsync();
                    result = true;
                }
                if (result)
                {
                    TempData["SuccessMessage"] = "Your review has been deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Review not found or you don't have permission to delete it.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting review: {ex.Message}";
            }

            return RedirectToAction("Details", "Games", new { id = gameId });
        }
    }
}