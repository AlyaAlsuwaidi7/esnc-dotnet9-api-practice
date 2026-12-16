using CampusCafe.Api.Data;
using CampusCafe.Api.Models;
using CampusCafe.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusCafe.Api.Controllers
{
    [Route("api")]
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly CafeDbContext _context;
        public MainController(CafeDbContext context)
        {
            _context = context;
        }
        [HttpGet("products")]//Ok
        public IActionResult Get(string? category)
        {
            var result = _context.Product.Include(x => x.Category).ToList();
            if (category != null)
                result = result.Where(x => x.Category?.Name == category).ToList();
            var products = result.Select(x => new { x.ProductId, x.Name, x.Price, x.IsAvailable, Category = x.Category?.Name }).ToList();
            return Ok(products);
        }
        [HttpGet("products/{id}")]//Ok, NotFound
        public IActionResult GetById(int id)
        {
            var product = _context.Product.FirstOrDefault(x => x.ProductId == id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }
        [HttpPost("products")]//Created, BadRequest, Conflict
        public IActionResult Create(Product newProduct)
        {
            if (newProduct.Name == null)
                return BadRequest("Name is required.");
            var name = _context.Product.FirstOrDefault(x => x.Name == newProduct.Name);
            if (name != null)
                return Conflict("Name must be new.");
            if (newProduct.Name.Length > 80)
                return BadRequest("Name length must be 80 or less.");
            if (newProduct.Price <= 0)
                return BadRequest("Price must be above 0.");
            var category = _context.Category.FirstOrDefault(x => x.CategoryId == newProduct.CategoryId);
            if (category == null)
                return BadRequest("Category must exist");

            _context.Product.Add(newProduct);
            _context.SaveChanges();

            return Created(nameof(Get), newProduct);
        }//Order of if statements: null or not, same or not, length
        [HttpPut("products/{id}")]//NoContent, BadRequest, NotFound
        public IActionResult Update(int id, Product update)
        {
            var newProduct = _context.Product.FirstOrDefault(x => x.ProductId == id);
            if (newProduct == null)
                return NotFound();
            if (update.Name == null)
                return BadRequest("Name is required.");
            if (update.Name.Length > 80)
                return BadRequest("Name length must be 80 or less.");
            if (update.Price <= 0)
                return BadRequest("Price must be above 0.");
            var category = _context.Category.FirstOrDefault(x => x.CategoryId == update.CategoryId);
            if (category == null)
                return BadRequest("Category must exist");
            newProduct.Name = update.Name;
            newProduct.Price = update.Price;
            newProduct.CategoryId = update.CategoryId;
            newProduct.IsAvailable = update.IsAvailable;

            _context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("products/{id}")]//NoContent, NotFound, Conflict
        public IActionResult Delete(int id)
        {
            var product = _context.Product.FirstOrDefault(x => x.ProductId == id);
            if (product == null)
                return NotFound();
            var order = _context.CafeOrder.FirstOrDefault(x => x.ProductId == id);
            if (order != null)
                return Conflict("An ordered product cannot be deleted.");
            _context.Product.Remove(product);
            _context.SaveChanges();

            return NoContent();
        }
        [HttpGet("students/search")]//Ok
        public IActionResult Search(string? name)
        {
            var result = _context.Student.ToList();
            if (name != null)
                name = name.ToLower();
            result = result.Where(x => x.FullName.ToLower().Contains(name) || x.CardNumber.ToLower().Contains(name)).ToList();
            return Ok(result);
        }
        [HttpPost("orders")]//Created, BadRequest, NotFound, Conflict
        public IActionResult Order(CafeOrder newOrder)
        {
            int studentId = newOrder.StudentId;
            int productId = newOrder.ProductId;
            int quantity = newOrder.Quantity;
            // always do if id == null
            var student = _context.Student.FirstOrDefault(x => x.StudentId == studentId);
            if (student == null)
                return NotFound();

            var product = _context.Product.FirstOrDefault(x => x.ProductId == productId);
            if (product == null)
                return NotFound();
            if (product.IsAvailable == false)
                return Conflict("The product is currently unavailable.");

            if (quantity < 1)
                return BadRequest("Quantity cannot be less than 1.");
            decimal subtotal = quantity * product.Price;
            decimal discount = Math.Round(subtotal * (student.DiscountPercent/100), 2, MidpointRounding.AwayFromZero);
            decimal total = OrderTotalCalculator.CalculateTotal(subtotal, student.DiscountPercent);
            newOrder.PlacedOn = DateOnly.FromDateTime(DateTime.Now); //Check if this converts to datetime or dateonly, i only need dateonly to match with sql data
            newOrder.Subtotal = subtotal;
            newOrder.Discount = discount;
            newOrder.Total = total;
            newOrder.Status = "Pending";

            _context.CafeOrder.Add(newOrder);
            _context.SaveChanges();

            return Created("", new
            {
                orderId = newOrder.OrderId,
                studentName = student.FullName,
                productName = product.Name,
                quantity = newOrder.Quantity,
                unitPrice = product.Price,
                subtotal = newOrder.Subtotal,
                discount = newOrder.Discount,
                total = newOrder.Total,
                status = newOrder.Status
            });
        }
        [HttpPost("orders/{id}/cancel")]//Ok, NotFound, Conflict
        public IActionResult Cancel(int id)
        {
            var order = _context.CafeOrder.FirstOrDefault(x => x.OrderId == id);
            if (order == null)
                return NotFound();
            if (order.Status != "Pending")
                return Conflict("Only pending orders can be cancelled.");
            order.Status = "Cancelled";
            _context.SaveChanges();
            return Ok(order);
        }
    }
}
