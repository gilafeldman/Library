using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerBL bl = new CustomerBL();

        [HttpGet]
        public IEnumerable<Customer>? Get()
        {
            return bl.GetAll();
        }

        [HttpGet("{id}")]
        public Customer? Get(string id)
        {
            return bl.GetById(id);
        }

        [HttpPost]
        public bool Post([FromBody] Customer value)
        {
            return bl.Add(value);
        }

        [HttpPut("{id}")]
        public bool Put(string id, [FromBody] Customer value)
        {
            return bl.Update(id, value);
        }

        [HttpDelete("{id}")]
        public bool Delete(string id)
        {
            return bl.Delete(id);
        }
    }
}
