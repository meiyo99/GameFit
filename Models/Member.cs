using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GameFit.Models
{
    public class Member : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;


        [Required]
        public DateTime DateJoined { get; set; } = DateTime.UtcNow;

        public int? GymId { get; set; }
        public Gym? Gym { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

}