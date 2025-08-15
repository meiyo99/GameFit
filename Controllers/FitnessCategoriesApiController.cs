using GameFit.DTO;
using GameFit.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameFit.Controllers
{
    [Route("api/fitness-categories")]
    [ApiController]
    public class FitnessCategoriesApiController : ControllerBase
    {
        private readonly IFitnessCategoryService _fitnessCategoryService;

        public FitnessCategoriesApiController(IFitnessCategoryService fitnessCategoryService)
        {
            _fitnessCategoryService = fitnessCategoryService;
        }

        /// <summary>
        /// Get all fitness categories
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FitnessCategoryDto>>> GetFitnessCategories()
        {
            var categories = await _fitnessCategoryService.GetAllFitnessCategoriesAsync();
            return Ok(categories);
        }

        /// <summary>
        /// Get fitness category by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<FitnessCategoryDto>> GetFitnessCategory(int id)
        {
            var category = await _fitnessCategoryService.GetFitnessCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound($"Fitness category with ID {id} not found.");
            }
            return Ok(category);
        }

        /// <summary>
        /// Create a new fitness category (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<FitnessCategoryDto>> CreateFitnessCategory(FitnessCategoryCreateUpdateDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var category = await _fitnessCategoryService.CreateFitnessCategoryAsync(categoryDto);
                return CreatedAtAction(nameof(GetFitnessCategory), new { id = category.Id }, category);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating fitness category: {ex.Message}");
            }
        }

        /// <summary>
        /// Update fitness category (Admin only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateFitnessCategory(int id, FitnessCategoryCreateUpdateDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _fitnessCategoryService.UpdateFitnessCategoryAsync(id, categoryDto);
                if (!result)
                {
                    return NotFound($"Fitness category with ID {id} not found.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating fitness category: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete fitness category (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteFitnessCategory(int id)
        {
            try
            {
                var result = await _fitnessCategoryService.DeleteFitnessCategoryAsync(id);
                if (!result)
                {
                    return NotFound($"Fitness category with ID {id} not found.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting fitness category: {ex.Message}");
            }
        }
    }
}