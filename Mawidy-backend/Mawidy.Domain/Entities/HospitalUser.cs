using System;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class HospitalUser
    {
        [Key]
        public int UserId { set; get; }

        [Required]
        [MaxLength(100)]
        public string FullName { set; get; } = string.Empty;

        [Required]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
        public string Email { set; get; } = string.Empty;

        [Required]
        public string PasswordHash { set; get; } = string.Empty;

        public bool IsActive { set; get; }
        public DateTime CreatedAt { set; get; } = DateTime.Now;

        public int HospitalId { get; set; }
        public Hospital? Hospital { get; set; }
    }
}
