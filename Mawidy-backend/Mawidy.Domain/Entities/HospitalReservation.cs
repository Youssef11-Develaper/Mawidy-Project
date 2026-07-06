using System;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class HospitalReservation
    {
        [Key]
        public int ReservationId { set; get; }

        [Required]
        public string PatientName { set; get; } = string.Empty;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$")]
        public string PatientPhone { set; get; } = string.Empty;

        [Required]
        public string CaseDescription { set; get; } = string.Empty;

        [Required]
        public string Status { set; get; } = "Pending";

        [Range(1, 120, ErrorMessage = "Arrival Time between 1 and 120 minutes")]
        public int ETA { set; get; }

        public DateTime ReservedAt { set; get; } = DateTime.Now;
        public DateTime ExpiresAt { set; get; } = DateTime.Now.AddMinutes(30);

        public int HospitalId { get; set; }
        public Hospital? Hospital { get; set; }

        public int BedTypeId { get; set; }
        public HospitalBedType? BedType { set; get; }

        public int? BedId { get; set; }
        public HospitalBed? Bed { get; set; }
    }
}
