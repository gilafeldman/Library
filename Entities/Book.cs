using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Book
    {
        public int BookId { get; set; }

        [MaxLength(50)]
        public string BookName { get; set; } = string.Empty;

        public int WriterId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Writer Writer { get; set; } = null!;

        public int CategoryId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Category Category { get; set; } = null!;

        public virtual ICollection<Copy> Copies { get; set; } = new List<Copy>();
    }
}
