using BelleCroissant.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BelleCroissant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private static List<Customer> customers = new List<Customer>();
        [HttpGet]
        public IActionResult Get(string name, string email, int page = 1, int pageSize = 10)
        {
            var result = customers.Skip((page - 1) * pageSize).Take(pageSize);
            if (name != null)
                result = result.Where(x => x.FullName.Contains(name)).ToList();
            if (email != null)
                result = result.Where(x => x.Email == email).ToList();

            return Ok(customers);
        }
        [HttpPost("register")]
        public IActionResult Create(Customer customer)
        {
            customer.CustomerId = customers.Count + 1;
            customer.JoinedAt = DateTime.Now;
            customers.Add(customer);
            return Created(nameof(Get), customer);
        }
    }
}
