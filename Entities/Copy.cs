using Microsoft.EntityFrameworkCore;

namespace Entities
{
    public class Copy
    {
        public int CopyId { get; set; }

        public int BookId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Book Book { get; set; } = null!;

        public virtual ICollection<BorrowItem> BorrowItems { get; set; } = new List<BorrowItem>();
    }
}
