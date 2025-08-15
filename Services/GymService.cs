using GameFit.Data;
using GameFit.DTO;
using GameFit.Interfaces;
using GameFit.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Services
{
    public class GymService : IGymService
    {
        private readonly GameFitDbContext _context;

        public GymService(GameFitDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GymDto>> GetAllGymsAsync()
        {
            return await _context.Gyms
                .Include(g => g.Members)
                .Select(g => new GymDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Address = g.Address,
                    City = g.City,
                    Phone = g.Phone,
                    Email = g.Email,
                    MembershipFee = g.MembershipFee,
                    MemberCount = g.Members.Count
                })
                .ToListAsync();
        }

        public async Task<GymDto?> GetGymByIdAsync(int id)
        {
            var gym = await _context.Gyms
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gym == null) return null;

            return new GymDto
            {
                Id = gym.Id,
                Name = gym.Name,
                Address = gym.Address,
                City = gym.City,
                Phone = gym.Phone,
                Email = gym.Email,
                MembershipFee = gym.MembershipFee,
                MemberCount = gym.Members.Count
            };
        }

        public async Task<GymDto> CreateGymAsync(GymCreateUpdateDto gymDto)
        {
            var gym = new Gym
            {
                Name = gymDto.Name,
                Address = gymDto.Address,
                City = gymDto.City,
                Phone = gymDto.Phone,
                Email = gymDto.Email,
                MembershipFee = gymDto.MembershipFee
            };

            _context.Gyms.Add(gym);
            await _context.SaveChangesAsync();

            return await GetGymByIdAsync(gym.Id) ?? throw new InvalidOperationException("Failed to create gym");
        }

        public async Task<bool> UpdateGymAsync(int id, GymCreateUpdateDto gymDto)
        {
            var gym = await _context.Gyms.FindAsync(id);
            if (gym == null) return false;

            gym.Name = gymDto.Name;
            gym.Address = gymDto.Address;
            gym.City = gymDto.City;
            gym.Phone = gymDto.Phone;
            gym.Email = gymDto.Email;
            gym.MembershipFee = gymDto.MembershipFee;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteGymAsync(int id)
        {
            var gym = await _context.Gyms.FindAsync(id);
            if (gym == null) return false;

            _context.Gyms.Remove(gym);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<GymDto>> SearchGymsByCityAsync(string city)
        {
            return await _context.Gyms
                .Include(g => g.Members)
                .Where(g => g.City.Contains(city))
                .Select(g => new GymDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Address = g.Address,
                    City = g.City,
                    Phone = g.Phone,
                    Email = g.Email,
                    MembershipFee = g.MembershipFee,
                    MemberCount = g.Members.Count
                })
                .ToListAsync();
        }
    }
}