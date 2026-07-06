using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class HospitalBedType
    {
        [Key]
        public int BedTypeId { set; get; }

        [Required]
        [MaxLength(100)]
        public string Name { set; get; } = string.Empty;

        public string? Description { set; get; }

        public ICollection<HospitalBed>? Beds { get; set; }       
        public ICollection<HospitalReservation>? Reservations { get; set; }
    }
}
