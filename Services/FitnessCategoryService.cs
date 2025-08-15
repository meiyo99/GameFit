using GameFit.Data;
using GameFit.DTO;
using GameFit.Interfaces;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Services
{
    public class FitnessCategoryService : IFitnessCategoryService
    {
        private readonly GameFitDbContext _context;

        public FitnessCategoryService(GameFitDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FitnessCategoryDto>> GetAllFitnessCategoriesAsync()
        {
            return await _context.FitnessCategories
                .Include(fc => fc.GameFitnessCategories)
                .Select(fc => new FitnessCategoryDto
                {
                    Id = fc.Id,
                    CategoryName = fc.CategoryName,
                    Description = fc.Description,
                    GameCount = fc.GameFitnessCategories.Count
                })
                .ToListAsync();
        }

        public async Task<FitnessCategoryDto?> GetFitnessCategoryByIdAsync(int id)
        {
            var category = await _context.FitnessCategories
                .Include(fc => fc.GameFitnessCategories)
                .FirstOrDefaultAsync(fc => fc.Id == id);

            if (category == null) return null;

            return new FitnessCategoryDto
            {
                Id = category.Id,
                CategoryName = category.CategoryName,
                Description = category.Description,
                GameCount = category.GameFitnessCategories.Count
            };
        }

        public async Task<FitnessCategoryDto> CreateFitnessCategoryAsync(FitnessCategoryCreateUpdateDto categoryDto)
        {
            var category = new FitnessCategory
            {
                CategoryName = categoryDto.CategoryName,
                Description = categoryDto.Description
            };

            _context.FitnessCategories.Add(category);
            await _context.SaveChangesAsync();

            return await GetFitnessCategoryByIdAsync(category.Id) ?? throw new InvalidOperationException("Failed to create fitness category");
        }

        public async Task<bool> UpdateFitnessCategoryAsync(int id, FitnessCategoryCreateUpdateDto categoryDto)
        {
            var category = await _context.FitnessCategories.FindAsync(id);
            if (category == null) return false;

            category.CategoryName = categoryDto.CategoryName;
            category.Description = categoryDto.Description;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteFitnessCategoryAsync(int id)
        {
            var category = await _context.FitnessCategories.FindAsync(id);
            if (category == null) return false;

            _context.FitnessCategories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}