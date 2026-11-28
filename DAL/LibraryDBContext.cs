using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class LibraryDBContext : DbContext
    {
        public DbSet<Writer> Writers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Copy> Copies { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        public DbSet<BorrowItem> BorrowItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (Environment.UserName == "WIN 11")
                {
                    optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LibraryDB_v2;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False");
                }
                else
                {
                    optionsBuilder.UseSqlServer("Data Source=library;Initial Catalog=LibraryDB_YourName_v2;User ID=tichnut;Password=1234;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True");
                }
            }
        }
    }
}
