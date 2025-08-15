using GameFit.Models;

namespace GameFit.DTO
{
    public class MemberDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime DateJoined { get; set; }
        public string? GymName { get; set; }
        public int ReviewCount { get; set; }
        public int GamesPlayed { get; set; }
    }

    public class MemberCreateDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int? GymId { get; set; }
    }

    public class MemberUpdateDto
    {
        public string Name { get; set; } = null!;
        public int? GymId { get; set; }
    }
}