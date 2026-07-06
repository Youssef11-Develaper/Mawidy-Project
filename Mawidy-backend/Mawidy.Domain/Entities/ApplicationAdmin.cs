using System;
using System.ComponentModel.DataAnnotations;

namespace Mawidy.Domain.Entities
{
    public class ApplicationAdmin : ApplicationUser
    {
        [MaxLength(100)]
        public string AdminFullName { get; set; } = string.Empty;

        public DateTime? LastLoginAt { get; set; }
    }
}
