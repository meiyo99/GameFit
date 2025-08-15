using GameFit.DTO;
using GameFit.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GameFit.Models;
using System.Security.Claims;

namespace GameFit.Controllers
{
    [Route("api/reviews")]
    [ApiController]
    public class ReviewsApiController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<Member> _userManager;

        public ReviewsApiController(IReviewService reviewService, UserManager<Member> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        /// <summary>
        /// Get all moderated reviews
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        /// <summary>
        /// Get review by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            if (review == null)
            {
                return NotFound($"Review with ID {id} not found.");
            }
            return Ok(review);
        }

        /// <summary>
        /// Get reviews by game
        /// </summary>
        [HttpGet("game/{gameId}")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsByGame(int gameId)
        {
            var reviews = await _reviewService.GetReviewsByGameAsync(gameId);
            return Ok(reviews);
        }

        /// <summary>
        /// Get reviews by member
        /// </summary>
        [HttpGet("member/{memberId}")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsByMember(string memberId)
        {
            var reviews = await _reviewService.GetReviewsByMemberAsync(memberId);
            return Ok(reviews);
        }

        /// <summary>
        /// Create a new review (Members only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Member")]
        public async Task<ActionResult<ReviewDto>> CreateReview(ReviewCreateDto reviewDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found.");
            }

            try
            {
                var canReview = await _reviewService.CanMemberReviewGameAsync(userId, reviewDto.GameId);
                if (!canReview)
                {
                    return BadRequest("You have already reviewed this game or the game does not exist.");
                }

                var review = await _reviewService.CreateReviewAsync(userId, reviewDto);
                return CreatedAtAction(nameof(GetReview), new { id = review.Id }, review);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating review: {ex.Message}");
            }
        }

        /// <summary>
        /// Update review (Author only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Member")]
        public async Task<IActionResult> UpdateReview(int id, ReviewUpdateDto reviewDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found.");
            }

            try
            {
                var result = await _reviewService.UpdateReviewAsync(id, userId, reviewDto);
                if (!result)
                {
                    return NotFound("Review not found or you don't have permission to update it.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating review: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete review (Author only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Member")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found.");
            }

            try
            {
                var result = await _reviewService.DeleteReviewAsync(id, userId);
                if (!result)
                {
                    return NotFound("Review not found or you don't have permission to delete it.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting review: {ex.Message}");
            }
        }

        /// <summary>
        /// Get unmoderated reviews (Admin only)
        /// </summary>
        [HttpGet("unmoderated")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetUnmoderatedReviews()
        {
            var reviews = await _reviewService.GetUnmoderatedReviewsAsync();
            return Ok(reviews);
        }

        /// <summary>
        /// Moderate review (Admin only)
        /// </summary>
        [HttpPatch("{id}/moderate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ModerateReview(int id, [FromBody] bool isModerated)
        {
            try
            {
                var result = await _reviewService.ModerateReviewAsync(id, isModerated);
                if (!result)
                {
                    return NotFound($"Review with ID {id} not found.");
                }
                return Ok(new { message = $"Review {(isModerated ? "approved" : "rejected")} successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error moderating review: {ex.Message}");
            }
        }

        /// <summary>
        /// Check if member can review a game
        /// </summary>
        [HttpGet("can-review/{gameId}")]
        [Authorize(Roles = "Member")]
        public async Task<ActionResult<bool>> CanReviewGame(int gameId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found.");
            }

            var canReview = await _reviewService.CanMemberReviewGameAsync(userId, gameId);
            return Ok(canReview);
        }
    }
}