using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mawidy.Domain.Entities
{
    public class HospitalBed
    {
        [Key]   
        public int BedId { set; get; }

        [Required]
        public string BedNumber { set; get; } = string.Empty;

        [Required]
        public string Status { set; get; } = "Available";

        public int HospitalId { set; get; }
        public Hospital Hospital { set; get; } = null!;

        public int BedTypeId { set; get; }
        public HospitalBedType? BedType { set; get; }
    }
}
