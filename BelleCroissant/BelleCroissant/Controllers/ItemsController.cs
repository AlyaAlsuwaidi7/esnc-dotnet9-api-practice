using BelleCroissant.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BelleCroissant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        [HttpGet("{id}/items")]
        [HttpDelete("{id}/reviews/{reviewId}")]
    }
}
