using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Entities
{
    public class Customer
    {
        [MaxLength(9)]
        public string CustomerId { get; set; } = string.Empty;

        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Address { get; set; }

        [Precision(10, 2)]
        public decimal FineAmount { get; set; }

        [JsonIgnore]
        public virtual ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
    }
}
