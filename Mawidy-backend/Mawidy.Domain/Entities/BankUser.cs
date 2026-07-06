using System.Collections.Generic;

namespace Mawidy.Domain.Entities
{
    public class BankUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsEmployee { get; set; } = false;
        public int? BankBranchId { get; set; }
        public BankBranch? BankBranch { get; set; }

        public ICollection<BankAppointment> BankAppointments { get; set; } = new List<BankAppointment>();
    }
}
