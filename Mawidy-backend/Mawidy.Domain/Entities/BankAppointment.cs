using System;

namespace Mawidy.Domain.Entities
{
    public class BankAppointment
    {
        public int Id { get; set; }
        public string Service { get; set; } = string.Empty; // "account" | "loan" | "mortgage" | "wealth" | "cards" | "business"
        
        public int BankBranchId { get; set; }
        public BankBranch BankBranch { get; set; } = null!;

        public string Date { get; set; } = string.Empty; // yyyy-MM-dd
        public string Time { get; set; } = string.Empty; // HH:mm
        public string? Notes { get; set; }
        
        public string Status { get; set; } = "confirmed"; // confirmed | cancelled | completed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? EmployeeRemarks { get; set; }

        public int BankUserId { get; set; }
        public BankUser BankUser { get; set; } = null!;
    }
}
