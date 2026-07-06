using System;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class HospitalBlockedPhone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$")]
        public string Phone { get; set; } = string.Empty;

        public int HospitalId { get; set; }
        public Hospital? Hospital { get; set; }

        public string? Reason { get; set; }
        public DateTime BlockedAt { get; set; } = DateTime.Now;
    }
}
