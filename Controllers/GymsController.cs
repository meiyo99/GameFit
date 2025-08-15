using GameFit.Data;
using GameFit.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Controllers
{
    public class GymsController : Controller
    {
        private readonly GameFitDbContext _context;

        public GymsController(GameFitDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var gyms = await _context.Gyms
                .Include(g => g.Members)
                .Select(g => new GymDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Address = g.Address,
                    City = g.City,
                    Phone = g.Phone,
                    Email = g.Email,
                    MembershipFee = g.MembershipFee,
                    MemberCount = g.Members.Count()
                })
                .ToListAsync();
            
            return View(gyms);
        }

        public async Task<IActionResult> Details(int id)
        {
            var gym = await _context.Gyms
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == id);
            
            if (gym == null)
            {
                return NotFound();
            }

            var gymDto = new GymDto
            {
                Id = gym.Id,
                Name = gym.Name,
                Address = gym.Address,
                City = gym.City,
                Phone = gym.Phone,
                Email = gym.Email,
                MembershipFee = gym.MembershipFee,
                MemberCount = gym.Members.Count()
            };

            return View(gymDto);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(GymCreateUpdateDto gymDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var gym = new Gym
                    {
                        Name = gymDto.Name,
                        Address = gymDto.Address,
                        City = gymDto.City,
                        Phone = gymDto.Phone,
                        Email = gymDto.Email,
                        MembershipFee = gymDto.MembershipFee
                    };

                    _context.Gyms.Add(gym);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Gym created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating gym: {ex.Message}");
                }
            }
            
            return View(gymDto);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var gym = await _context.Gyms.FindAsync(id);
            if (gym == null)
            {
                return NotFound();
            }

            var gymDto = new GymCreateUpdateDto
            {
                Name = gym.Name,
                Address = gym.Address,
                City = gym.City,
                Phone = gym.Phone,
                Email = gym.Email,
                MembershipFee = gym.MembershipFee
            };

            ViewBag.GymId = id;
            return View(gymDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, GymCreateUpdateDto gymDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var gym = await _context.Gyms.FindAsync(id);
                    if (gym == null)
                    {
                        return NotFound();
                    }

                    gym.Name = gymDto.Name;
                    gym.Address = gymDto.Address;
                    gym.City = gymDto.City;
                    gym.Phone = gymDto.Phone;
                    gym.Email = gymDto.Email;
                    gym.MembershipFee = gymDto.MembershipFee;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Gym updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating gym: {ex.Message}");
                }
            }

            return View(gymDto);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var gym = await _context.Gyms
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == id);
            
            if (gym == null)
            {
                return NotFound();
            }

            var gymDto = new GymDto
            {
                Id = gym.Id,
                Name = gym.Name,
                Address = gym.Address,
                City = gym.City,
                Phone = gym.Phone,
                Email = gym.Email,
                MembershipFee = gym.MembershipFee,
                MemberCount = gym.Members.Count()
            };

            return View(gymDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var gym = await _context.Gyms.FindAsync(id);
                if (gym != null)
                {
                    _context.Gyms.Remove(gym);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Gym deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Gym not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting gym: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}