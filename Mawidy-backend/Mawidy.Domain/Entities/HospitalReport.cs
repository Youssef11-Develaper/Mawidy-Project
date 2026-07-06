using System;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class HospitalReport
    {
        [Key]
        public int ReportId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Invalid Egyptian phone number")]
        public string PatientPhone { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string HospitalName { get; set; } = string.Empty;

        [Required]
        public string Complaint { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
