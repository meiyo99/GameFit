using GameFit.Data;
using GameFit.DTO;
using GameFit.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Services
{
    public class MemberService : IMemberService
    {
        private readonly GameFitDbContext _context;

        public MemberService(GameFitDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            return await _context.Members
                .Include(m => m.Gym)
                .Include(m => m.Reviews)
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Email = m.Email ?? string.Empty,
                    DateJoined = m.DateJoined,
                    GymName = m.Gym != null ? m.Gym.Name : null,
                    ReviewCount = m.Reviews.Count(r => r.IsModerated),
                    GamesPlayed = 0
                })
                .ToListAsync();
        }

        public async Task<MemberDto?> GetMemberByIdAsync(string id)
        {
            var member = await _context.Members
                .Include(m => m.Gym)
                .Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null) return null;

            return new MemberDto
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email ?? string.Empty,
                DateJoined = member.DateJoined,
                GymName = member.Gym?.Name,
                ReviewCount = member.Reviews.Count(r => r.IsModerated),
                GamesPlayed = 0
            };
        }

        public async Task<bool> UpdateMemberAsync(string id, MemberUpdateDto memberDto)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return false;

            member.Name = memberDto.Name;
            member.GymId = memberDto.GymId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMemberAsync(string id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MemberDto>> GetMembersByGymAsync(int gymId)
        {
            return await _context.Members
                .Include(m => m.Gym)
                .Include(m => m.Reviews)
                .Where(m => m.GymId == gymId)
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Email = m.Email ?? string.Empty,
                    DateJoined = m.DateJoined,
                    GymName = m.Gym != null ? m.Gym.Name : null,
                    ReviewCount = m.Reviews.Count(r => r.IsModerated),
                    GamesPlayed = 0
                })
                .ToListAsync();
        }


    }
}