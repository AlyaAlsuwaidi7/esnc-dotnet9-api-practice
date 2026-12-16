using BelleCroissant.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BelleCroissant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private static List<Order> order = new List<Order>();
        [HttpGet]
        [HttpPost]
        [HttpPut("{id}")]
        [HttpPost("{id}/pay")]
        [HttpGet("{id}/items")]
    }
}
