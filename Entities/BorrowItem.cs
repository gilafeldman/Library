using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [PrimaryKey(nameof(BorrowId), nameof(CopyId))]
    public class BorrowItem
    {
        public int BorrowId { get; set; }
        public virtual Borrow Borrow { get; set; } = null!;

        public int CopyId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public virtual Copy Copy { get; set; } = null!;
        [Column(TypeName = "date")]
        public DateTime? ReturnDate { get; set; }
        public bool IsBookOk { get; set; } = true;
    }
}
