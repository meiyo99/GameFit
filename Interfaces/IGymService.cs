using GameFit.DTO;

namespace GameFit.Interfaces
{
    public interface IGymService
    {
        Task<IEnumerable<GymDto>> GetAllGymsAsync();
        Task<GymDto?> GetGymByIdAsync(int id);
        Task<GymDto> CreateGymAsync(GymCreateUpdateDto gymDto);
        Task<bool> UpdateGymAsync(int id, GymCreateUpdateDto gymDto);
        Task<bool> DeleteGymAsync(int id);
        Task<IEnumerable<GymDto>> SearchGymsByCityAsync(string city);
    }
}