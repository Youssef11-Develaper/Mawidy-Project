using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class Hospital
    {
        [Key]
        public int HospitalId { set; get; }

        [Required]
        [MaxLength(100)]
        public string Name { set; get; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { set; get; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { set; get; } = string.Empty;

        [Required]
        public decimal Latitude { set; get; }

        [Required]
        public decimal Longitude { set; get; }

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$")]
        public string Phone { set; get; } = string.Empty;
       
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
        public string Email { set; get; } = string.Empty;

        public string? Description { set; get; }
        public bool IsActive { set; get; }
        public DateTime CreatedAt { set; get; } = DateTime.Now;

        public ICollection<HospitalBed>? Beds { set; get; }
        public ICollection<HospitalReservation>? Reservations { get; set; }
        public ICollection<HospitalUser>? HospitalUsers { get; set; }
    }
}
