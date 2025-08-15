using System.ComponentModel.DataAnnotations;

namespace GameFit.Models
{
    public class Gym
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(300)]
        public string Address { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = null!;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [Range(0, 10000)]
        public decimal MembershipFee { get; set; }

        public ICollection<Member> Members { get; set; } = new List<Member>();
    }
}