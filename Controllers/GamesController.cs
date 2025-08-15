using GameFit.Data;
using GameFit.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Controllers
{
    public class GamesController : Controller
    {
        private readonly GameFitDbContext _context;

        public GamesController(GameFitDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var games = await _context.Games
                .Include(g => g.GameFitnessCategories)
                .ThenInclude(gfc => gfc.FitnessCategory)
                .Include(g => g.Reviews)
                .Select(g => new GameDto
                {
                    Id = g.Id,
                    Title = g.Title,
                    Description = g.Description,
                    Genre = g.Genre,
                    Platform = g.Platform,
                    ReleaseDate = g.ReleaseDate,
                    Developer = g.Developer,
                    Publisher = g.Publisher,
                    Price = g.Price,
                    AverageRating = g.AverageRating,
                    ImageUrl = g.ImageUrl,
                    FitnessCategories = g.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                    ReviewCount = g.Reviews.Count(r => r.IsModerated)
                })
                .ToListAsync();
            
            return View(games);
        }

        public async Task<IActionResult> Details(int id)
        {
            var game = await _context.Games
                .Include(g => g.GameFitnessCategories)
                .ThenInclude(gfc => gfc.FitnessCategory)
                .Include(g => g.Reviews)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return NotFound();

            var gameDto = new GameDto
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                Genre = game.Genre,
                Platform = game.Platform,
                ReleaseDate = game.ReleaseDate,
                Developer = game.Developer,
                Publisher = game.Publisher,
                Price = game.Price,
                AverageRating = game.AverageRating,
                ImageUrl = game.ImageUrl,
                FitnessCategories = game.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                ReviewCount = game.Reviews.Count(r => r.IsModerated)
            };
            return View(gameDto);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.FitnessCategories = await _context.FitnessCategories.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(GameCreateUpdateDto gameDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var game = new Game
                    {
                        Title = gameDto.Title,
                        Description = gameDto.Description,
                        Genre = gameDto.Genre,
                        Platform = gameDto.Platform,
                        ReleaseDate = gameDto.ReleaseDate,
                        Developer = gameDto.Developer,
                        Publisher = gameDto.Publisher,
                        Price = gameDto.Price,
                        ImageUrl = gameDto.ImageUrl,
                        AverageRating = 0
                    };

                    _context.Games.Add(game);
                    await _context.SaveChangesAsync();

                    foreach (var categoryId in gameDto.FitnessCategoryIds)
                    {
                        _context.GameFitnessCategories.Add(new GameFitnessCategory
                        {
                            GameId = game.Id,
                            FitnessCategoryId = categoryId
                        });
                    }
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Game created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating game: {ex.Message}");
                }
            }
            
            ViewBag.FitnessCategories = await _context.FitnessCategories.ToListAsync();
            return View(gameDto);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var game = await _context.Games
                .Include(g => g.GameFitnessCategories)
                .FirstOrDefaultAsync(g => g.Id == id);
            
            if (game == null)
            {
                return NotFound();
            }

            var gameDto = new GameCreateUpdateDto
            {
                Title = game.Title,
                Description = game.Description,
                Genre = game.Genre,
                Platform = game.Platform,
                ReleaseDate = game.ReleaseDate,
                Developer = game.Developer,
                Publisher = game.Publisher,
                Price = game.Price,
                ImageUrl = game.ImageUrl,
                FitnessCategoryIds = game.GameFitnessCategories.Select(gfc => gfc.FitnessCategoryId).ToList()
            };

            ViewBag.FitnessCategories = await _context.FitnessCategories.ToListAsync();
            ViewBag.GameId = id;
            return View(gameDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, GameCreateUpdateDto gameDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var game = await _context.Games.FindAsync(id);
                    if (game == null) return NotFound();

                    game.Title = gameDto.Title;
                    game.Description = gameDto.Description;
                    game.Genre = gameDto.Genre;
                    game.Platform = gameDto.Platform;
                    game.ReleaseDate = gameDto.ReleaseDate;
                    game.Developer = gameDto.Developer;
                    game.Publisher = gameDto.Publisher;
                    game.Price = gameDto.Price;
                    game.ImageUrl = gameDto.ImageUrl;

                    var existingCategories = await _context.GameFitnessCategories
                        .Where(gfc => gfc.GameId == id)
                        .ToListAsync();

                    _context.GameFitnessCategories.RemoveRange(existingCategories);

                    foreach (var categoryId in gameDto.FitnessCategoryIds)
                    {
                        _context.GameFitnessCategories.Add(new GameFitnessCategory
                        {
                            GameId = id,
                            FitnessCategoryId = categoryId
                        });
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Game updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating game: {ex.Message}");
                }
            }

            ViewBag.FitnessCategories = await _context.FitnessCategories.ToListAsync();
            return View(gameDto);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var game = await _context.Games
                .Include(g => g.GameFitnessCategories)
                .ThenInclude(gfc => gfc.FitnessCategory)
                .Include(g => g.Reviews)
                .FirstOrDefaultAsync(g => g.Id == id);
            
            if (game == null)
            {
                return NotFound();
            }

            var gameDto = new GameDto
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                Genre = game.Genre,
                Platform = game.Platform,
                ReleaseDate = game.ReleaseDate,
                Developer = game.Developer,
                Publisher = game.Publisher,
                Price = game.Price,
                AverageRating = game.AverageRating,
                ImageUrl = game.ImageUrl,
                FitnessCategories = game.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                ReviewCount = game.Reviews.Count(r => r.IsModerated)
            };
            
            return View(gameDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var game = await _context.Games.FindAsync(id);
                if (game != null)
                {
                    _context.Games.Remove(game);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Game deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Game not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting game: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}