using GameFit.DTO;
using GameFit.Models;

namespace GameFit.Interfaces
{
    public interface IGameService
    {
        Task<IEnumerable<GameDto>> GetAllGamesAsync();
        Task<GameDto?> GetGameByIdAsync(int id);
        Task<GameDto> CreateGameAsync(GameCreateUpdateDto gameDto);
        Task<bool> UpdateGameAsync(int id, GameCreateUpdateDto gameDto);
        Task<bool> DeleteGameAsync(int id);
        Task<IEnumerable<GameDto>> SearchGamesAsync(string? title = null, string? genre = null, CategoryType? category = null);
        Task<IEnumerable<GameDto>> GetGamesByFitnessCategoryAsync(int categoryId);
        Task<bool> AddFitnessCategoryToGameAsync(int gameId, int categoryId);
        Task<bool> RemoveFitnessCategoryFromGameAsync(int gameId, int categoryId);
        Task UpdateGameRatingAsync(int gameId);
    }
}