using System.Diagnostics;
using GameFit.Models;
using GameFit.Data;
using GameFit.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace GameFit.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly GameFitDbContext _context;

        public HomeController(ILogger<HomeController> logger, GameFitDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featuredGames = await _context.Games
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
                .Take(6)
                .ToListAsync();

            var recentReviews = await _context.Reviews
                .Include(r => r.Member)
                .Include(r => r.Game)
                .Where(r => r.IsModerated)
                .OrderByDescending(r => r.DateWritten)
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
                .Take(5)
                .ToListAsync();

            ViewBag.FeaturedGames = featuredGames;
            ViewBag.RecentReviews = recentReviews;
            
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
