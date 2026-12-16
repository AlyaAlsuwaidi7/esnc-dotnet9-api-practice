using BelleCroissant.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BelleCroissant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private static List<MenuItem> menuItems = new List<MenuItem>();
        [HttpGet]
        public IActionResult Get(string? name, string? category, decimal? maxPrice, int page = 1, int pageSize = 10)
        {
            var result = menuItems.Skip((page - 1) * pageSize).Take(pageSize);

            if (name != null)
                result = result.Where(x => x.Name.Contains(name));

            if (category != null)
                result = result.Where(x => x.Category.Name == category);

            if (maxPrice != null)
                result = result.Where(x => x.Price <= maxPrice);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var menuItem = menuItems.FirstOrDefault(x => x.ItemId == id);
            if (menuItem == null)
                return NotFound();
            return Ok(menuItem);
        }

        [HttpPost]
        public IActionResult Create(MenuItem menuItem)
        {
            menuItem.ItemId = menuItems.Count + 1;
            menuItems.Add(menuItem);
            return Created(nameof(Get), menuItem);
        }
        [HttpPatch("{id}")]
        public IActionResult Patch(int id, MenuItem update)
        {
            var menuItem = menuItems.FirstOrDefault(x => x.ItemId == id);
            if (menuItem == null)
                return NotFound();
            menuItem.Price = update.Price;
            menuItem.IsAvailable = update.IsAvailable;

            return Ok(menuItem);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var menuItem = menuItems.FirstOrDefault(x => x.ItemId == id);
            if (menuItem == null)
                return NotFound();
            menuItem.IsAvailable = false;
            return Ok(menuItem);
        }
        [HttpGet("availability")]
        public IActionResult GetAvailablity(int branchId)
        {
            var items = menuItems.Where(menuItem => branchMenus.Any(BranchMenu => BranchMenu.BranchId == )
            return Ok(items);
        }
    }
}
