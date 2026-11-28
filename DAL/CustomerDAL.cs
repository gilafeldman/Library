using Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CustomerDAL
    {
        public List<Customer>? GetAll()
        {
            try
            {
                using LibraryDBContext ctx = new LibraryDBContext();
                return ctx.Customers.ToList();
            }
            catch
            {
                return null;
            }
        }

        public Customer? GetById(string id)
        {
            try
            {
                using LibraryDBContext ctx = new LibraryDBContext();
                return ctx.Customers.Find(id);
            }
            catch
            {
                return null;
            }
        }

        public bool Add(Customer customer)
        {
            try
            {
                using LibraryDBContext ctx = new LibraryDBContext();
                ctx.Customers.Add(customer);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(Customer customer)
        {
            try
            {
                using LibraryDBContext ctx = new LibraryDBContext();
                ctx.Customers.Attach(customer);
                ctx.Entry(customer).State = EntityState.Modified;
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(string id)
        {
            try
            {
                using LibraryDBContext ctx = new LibraryDBContext();
                Customer? customer = ctx.Customers.Find(id);
                if (customer == null)
                    return false;

                ctx.Customers.Remove(customer);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
