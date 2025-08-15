using System.ComponentModel.DataAnnotations;

namespace GameFit.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public string MemberId { get; set; } = null!;
        public Member Member { get; set; } = null!;

        [Required]
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(2000)]
        public string ReviewText { get; set; } = null!;

        [Required]
        public DateTime DateWritten { get; set; } = DateTime.UtcNow;

        public bool IsModerated { get; set; } = false;
    }
}