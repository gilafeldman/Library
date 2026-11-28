using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Writer
    {
        public int WriterId { get; set; }

        [MaxLength(50)]
        public string WriterName { get; set; } = string.Empty;

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
