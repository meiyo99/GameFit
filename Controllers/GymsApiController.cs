using GameFit.DTO;
using GameFit.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameFit.Controllers
{
    [Route("api/gyms")]
    [ApiController]
    public class GymsApiController : ControllerBase
    {
        private readonly IGymService _gymService;

        public GymsApiController(IGymService gymService)
        {
            _gymService = gymService;
        }

        /// <summary>
        /// Get all gyms
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GymDto>>> GetGyms()
        {
            var gyms = await _gymService.GetAllGymsAsync();
            return Ok(gyms);
        }

        /// <summary>
        /// Get gym by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<GymDto>> GetGym(int id)
        {
            var gym = await _gymService.GetGymByIdAsync(id);
            if (gym == null)
            {
                return NotFound($"Gym with ID {id} not found.");
            }
            return Ok(gym);
        }

        /// <summary>
        /// Create a new gym (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<GymDto>> CreateGym(GymCreateUpdateDto gymDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var gym = await _gymService.CreateGymAsync(gymDto);
                return CreatedAtAction(nameof(GetGym), new { id = gym.Id }, gym);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating gym: {ex.Message}");
            }
        }

        /// <summary>
        /// Update gym (Admin only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateGym(int id, GymCreateUpdateDto gymDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _gymService.UpdateGymAsync(id, gymDto);
                if (!result)
                {
                    return NotFound($"Gym with ID {id} not found.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating gym: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete gym (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteGym(int id)
        {
            try
            {
                var result = await _gymService.DeleteGymAsync(id);
                if (!result)
                {
                    return NotFound($"Gym with ID {id} not found.");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting gym: {ex.Message}");
            }
        }

    }
}