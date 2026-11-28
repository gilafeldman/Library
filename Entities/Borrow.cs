using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Borrow
    {
        public int BorrowId { get; set; }

        [MaxLength(9)]
        public string CustomerId { get; set; } = string.Empty;
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Customer Customer { get; set; } = null!;

        [MaxLength(9)]
        public string EmployeeId { get; set; } = string.Empty;
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Employee Employee { get; set; } = null!;

        [Column(TypeName = "date")]
        public DateTime BorrowDate { get; set; }
        [Column(TypeName = "date")]
        public DateTime DueDate { get; set; }

        public virtual ICollection<BorrowItem> Items { get; set; } = new List<BorrowItem>();
    }
}
