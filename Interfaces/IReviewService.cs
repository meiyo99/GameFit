using GameFit.DTO;

namespace GameFit.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetAllReviewsAsync();
        Task<ReviewDto?> GetReviewByIdAsync(int id);
        Task<IEnumerable<ReviewDto>> GetReviewsByGameAsync(int gameId);
        Task<IEnumerable<ReviewDto>> GetReviewsByMemberAsync(string memberId);
        Task<ReviewDto> CreateReviewAsync(string memberId, ReviewCreateDto reviewDto);
        Task<bool> UpdateReviewAsync(int id, string memberId, ReviewUpdateDto reviewDto);
        Task<bool> DeleteReviewAsync(int id, string memberId);
        Task<bool> ModerateReviewAsync(int id, bool isModerated);
        Task<IEnumerable<ReviewDto>> GetUnmoderatedReviewsAsync();
        Task<bool> CanMemberReviewGameAsync(string memberId, int gameId);
    }
}