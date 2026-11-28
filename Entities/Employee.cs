using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Employee
    {
        [MaxLength(9)]
        public string EmployeeId { get; set; } = string.Empty;

        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public virtual ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
    }
}
