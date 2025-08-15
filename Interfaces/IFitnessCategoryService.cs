using GameFit.DTO;

namespace GameFit.Interfaces
{
    public interface IFitnessCategoryService
    {
        Task<IEnumerable<FitnessCategoryDto>> GetAllFitnessCategoriesAsync();
        Task<FitnessCategoryDto?> GetFitnessCategoryByIdAsync(int id);
        Task<FitnessCategoryDto> CreateFitnessCategoryAsync(FitnessCategoryCreateUpdateDto categoryDto);
        Task<bool> UpdateFitnessCategoryAsync(int id, FitnessCategoryCreateUpdateDto categoryDto);
        Task<bool> DeleteFitnessCategoryAsync(int id);
    }
}