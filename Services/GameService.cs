using GameFit.Data;
using GameFit.DTO;
using GameFit.Interfaces;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Services
{
    public class GameService : IGameService
    {
        private readonly GameFitDbContext _context;

        public GameService(GameFitDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GameDto>> GetAllGamesAsync()
        {
            return await _context.Games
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
                    AverageRating = g.AverageRating,
                    ImageUrl = g.ImageUrl,
                    FitnessCategories = g.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                    ReviewCount = g.Reviews.Count(r => r.IsModerated)
                })
                .ToListAsync();
        }

        public async Task<GameDto?> GetGameByIdAsync(int id)
        {
            var game = await _context.Games
                .Include(g => g.GameFitnessCategories)
                .ThenInclude(gfc => gfc.FitnessCategory)
                .Include(g => g.Reviews)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (game == null) return null;

            return new GameDto
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                Genre = game.Genre,
                Platform = game.Platform,
                ReleaseDate = game.ReleaseDate,
                Developer = game.Developer,
                Publisher = game.Publisher,
                AverageRating = game.AverageRating,
                ImageUrl = game.ImageUrl,
                FitnessCategories = game.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                ReviewCount = game.Reviews.Count(r => r.IsModerated)
            };
        }

        public async Task<GameDto> CreateGameAsync(GameCreateUpdateDto gameDto)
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

            return await GetGameByIdAsync(game.Id) ?? throw new InvalidOperationException("Failed to create game");
        }

        public async Task<bool> UpdateGameAsync(int id, GameCreateUpdateDto gameDto)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null) return false;

            game.Title = gameDto.Title;
            game.Description = gameDto.Description;
            game.Genre = gameDto.Genre;
            game.Platform = gameDto.Platform;
            game.ReleaseDate = gameDto.ReleaseDate;
            game.Developer = gameDto.Developer;
            game.Publisher = gameDto.Publisher;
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
            return true;
        }

        public async Task<bool> DeleteGameAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null) return false;

            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<GameDto>> SearchGamesAsync(string? title = null, string? genre = null, CategoryType? category = null)
        {
            var query = _context.Games
                .Include(g => g.GameFitnessCategories)
                .ThenInclude(gfc => gfc.FitnessCategory)
                .Include(g => g.Reviews)
                .AsQueryable();

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(g => g.Title.Contains(title));
            }

            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(g => g.Genre.Contains(genre));
            }

            if (category.HasValue)
            {
                query = query.Where(g => g.GameFitnessCategories.Any(gfc => gfc.FitnessCategory.CategoryName == category.Value));
            }

            return await query.Select(g => new GameDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                Genre = g.Genre,
                Platform = g.Platform,
                ReleaseDate = g.ReleaseDate,
                Developer = g.Developer,
                Publisher = g.Publisher,
                AverageRating = g.AverageRating,
                ImageUrl = g.ImageUrl,
                FitnessCategories = g.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                ReviewCount = g.Reviews.Count(r => r.IsModerated)
            }).ToListAsync();
        }

        public async Task<IEnumerable<GameDto>> GetGamesByFitnessCategoryAsync(int categoryId)
        {
            return await _context.Games
                .Include(g => g.GameFitnessCategories)
                .ThenInclude(gfc => gfc.FitnessCategory)
                .Include(g => g.Reviews)
                .Where(g => g.GameFitnessCategories.Any(gfc => gfc.FitnessCategoryId == categoryId))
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
                    AverageRating = g.AverageRating,
                    ImageUrl = g.ImageUrl,
                    FitnessCategories = g.GameFitnessCategories.Select(gfc => gfc.FitnessCategory.CategoryName.ToString()).ToList(),
                    ReviewCount = g.Reviews.Count(r => r.IsModerated)
                })
                .ToListAsync();
        }

        public async Task<bool> AddFitnessCategoryToGameAsync(int gameId, int categoryId)
        {
            var exists = await _context.GameFitnessCategories
                .AnyAsync(gfc => gfc.GameId == gameId && gfc.FitnessCategoryId == categoryId);

            if (exists) return false;

            _context.GameFitnessCategories.Add(new GameFitnessCategory
            {
                GameId = gameId,
                FitnessCategoryId = categoryId
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFitnessCategoryFromGameAsync(int gameId, int categoryId)
        {
            var gameCategory = await _context.GameFitnessCategories
                .FirstOrDefaultAsync(gfc => gfc.GameId == gameId && gfc.FitnessCategoryId == categoryId);

            if (gameCategory == null) return false;

            _context.GameFitnessCategories.Remove(gameCategory);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateGameRatingAsync(int gameId)
        {
            var game = await _context.Games
                .Include(g => g.Reviews)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null) return;

            var moderatedReviews = game.Reviews.Where(r => r.IsModerated).ToList();
            game.AverageRating = moderatedReviews.Any() ? (decimal)moderatedReviews.Average(r => r.Rating) : 0;

            await _context.SaveChangesAsync();
        }
    }
}