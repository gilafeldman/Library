using DAL;
using Entities;

namespace BL
{
    public class CustomerBL
    {
        private readonly CustomerDAL dal = new CustomerDAL();

        public List<Customer>? GetAll()
        {
            return dal.GetAll();
        }

        public Customer? GetById(string id)
        {
            return dal.GetById(id);
        }

        public bool Add(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerId))
                return false;

            return dal.Add(customer);
        }

        public bool Update(string id, Customer customer)
        {
            customer.CustomerId = id;
            return dal.Update(customer);
        }

        public bool Delete(string id)
        {
            return dal.Delete(id);
        }
    }
}
