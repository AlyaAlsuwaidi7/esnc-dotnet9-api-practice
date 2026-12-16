using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiCity.Models;
using WebApiCity.ViewModels;

namespace WebApiCity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        private readonly CityCatalogContext _db;
        public CitiesController(CityCatalogContext cityCatalogContext)
        {
            _db = cityCatalogContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<City>>> GetAll()
        {
            var list = await _db.Cities.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<City>> GetOne(int id)
        {
            var city = await _db.Cities.FindAsync(id);
            if (city == null)
                return NotFound();
            return Ok(city);
        }

        [HttpPost]
        public async Task<ActionResult<City>> Create(CityViewModel city)
        {
            var newCity = new City();
            newCity.Name = city.Name;
            newCity.Country = city.Country;
            newCity.Population = city.Population;
            newCity.IsCapital = city.IsCapital;

            _db.Cities.Add(newCity);
            await _db.SaveChangesAsync();

            return Created(nameof(GetOne), newCity);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> Update (int id, CityViewModel input)
        {
            var city = await _db.Cities.FindAsync(id);
            if (city == null)
                return NotFound();
            city.Name = input.Name;
            city.Country = input.Country;
            city.Population = input.Population;
            city.IsCapital = input.IsCapital;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var city = await _db.Cities.FindAsync(id);
            if (city == null)
                return NotFound();
            _db.Cities.Remove(city);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
