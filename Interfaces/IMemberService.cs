using GameFit.DTO;

namespace GameFit.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllMembersAsync();
        Task<MemberDto?> GetMemberByIdAsync(string id);
        Task<bool> UpdateMemberAsync(string id, MemberUpdateDto memberDto);
        Task<bool> DeleteMemberAsync(string id);
        Task<IEnumerable<MemberDto>> GetMembersByGymAsync(int gymId);
    }
}