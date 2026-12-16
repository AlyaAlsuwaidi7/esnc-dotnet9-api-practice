using FalconCourier.Api.Data;
using FalconCourier.Api.Models;
using FalconCourier.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace FalconCourier.Api.Controllers
{
    [Route("api")]
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly FalconDbContext _context;
        public MainController(FalconDbContext context)
        {
            _context = context;
        }
        [HttpGet("parcels")]//include zone, mention what is zone using if, 
        public IActionResult Get(string? zone)
        {
            var result = _context.Parcel.Include(x => x.Zone).ToList();
            if (zone != null)
                result = result.Where(x => x.Zone?.Name == zone).ToList();
            var parcel = result.Select(x => new { x.ParcelId, x.ZoneId, x.Description, x.Receiver, x.TrackingCode, x.WeightKg, x.IsActive, x.Zone?.Name }).ToList();
            return Ok(parcel);
        }

        [HttpGet("parcels/{id}")]
        public IActionResult GetById(int id)
        {
            var parcel = _context.Parcel.FirstOrDefault(x => x.ParcelId == id);
            if (parcel == null)
                return NotFound();
            return Ok(parcel);
        }

        [HttpPost("parcels")]
        public IActionResult Create(Parcel create)
        {
            if (create.Description == null)
                return BadRequest("Description field is required.");
            if (create.Description.Length > 120)
                return BadRequest("Description must be 120 or less.");

            if (create.Receiver == null)
                return BadRequest("Receiver field is required.");
            if (create.Receiver.Length > 80)
                return BadRequest("Receiver must be 80 or less.");

            if (create.TrackingCode == null)
                return BadRequest("Tracking code field is required.");
            var code = _context.Parcel.Where(x => x.TrackingCode == create.TrackingCode).ToList();
            if (code.Count != 0)//REVIEW
                return Conflict("Tracking code must not already exist.");

;           var zone = _context.Zone.Where(x => x.ZoneId == create.ZoneId).ToList();
            if (zone.Count == 0)//REVIEW
                return BadRequest("Zone must exist.");

            if (create.WeightKg <= 0)
                return BadRequest("Weight Kg must be above 0.");

            _context.Parcel.Add(create);
            _context.SaveChanges();

            return Created(nameof(Get), create);
        }

        [HttpPut("parcels/{id}")]
        public IActionResult Update(int id, Parcel update)
        {
            var create = _context.Parcel.FirstOrDefault(x => x.ParcelId == id);
            if (create == null)
                return NotFound();

            if (update.Description == null)
                return BadRequest("Description field is required.");
            if (update.Description.Length > 120)
                return BadRequest("Description must be 120 or less.");

            if (update.Receiver == null)
                return BadRequest("Receiver field is required.");
            if (update.Receiver.Length > 80)
                return BadRequest("Receiver must be 80 or less.");

            var zone = _context.Zone.Where(x => x.ZoneId == update.ZoneId).ToList();
            if (zone == null)
                return BadRequest("Zone must exist.");

            if (update.WeightKg <= 0)
                return BadRequest("Weight Kg must be above 0.");

            create.Description = update.Description;
            create.Receiver = update.Receiver;
            create.ZoneId = update.ZoneId;
            create.WeightKg = update.WeightKg;

            _context.Parcel.Add(update);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("parcels/{id}")]
        public IActionResult Delete(int id)
        {
            var parcel = _context.Parcel.FirstOrDefault(x => x.ParcelId == id);
            if (parcel == null)
                return NotFound();
            var pending = _context.Delivery.Where(x => x.ParcelId == id && x.Status == "Pending").ToList();
            if (pending != null)
                return Conflict("A parcel on pending delivery cannot be deleted.");
            _context.Parcel.Remove(parcel);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpGet("customers/search")]
        public IActionResult Search(string? name)
        {
            var result = _context.Customer.ToList();
            if (name != null)
                name = name.ToLower();
            result = result.Where(x => x.FullName.ToLower().Contains(name) || x.Email.ToLower().Contains(name)).ToList();
            return Ok(result);
        }

        [HttpPost("deliveries/{id}/deliver")]
        public IActionResult Deliver(int id, [FromBody] JsonElement body)
        {
            DateOnly deliveredOn = DateOnly.Parse(body.GetProperty("deliveredOn").GetString());
            var delivery = _context.Delivery.FirstOrDefault(x => x.DeliveryId == id);
            if (delivery == null)
                return NotFound();
            if (delivery.Status != "Pending")
                return Conflict("Only a pending parcel can be delivered.");
            if (delivery.PickedUpOn > deliveredOn)
                return BadRequest("The delivery date cannot be before the pick up date.");
            delivery.Status = "Delivered";
            delivery.DeliveredOn = deliveredOn;
            delivery.Charge = DeliveryChargeCalculator.CalculateCharge(delivery.DistanceKm);

            _context.SaveChanges();
            return Ok(delivery);
        }//When theres a post with no put, add [FromBody] JsonElement body
        //deliveredOn has to be date, but what we write is string so we GetString then DateOnly is what we Parse it to

        [HttpGet("deliveries/late")]//Ok, BadRequest
        public IActionResult Late(DateOnly asOf)
        {
            if (asOf > DateOnly.FromDateTime(DateTime.Today))
                return BadRequest("Date must be today or before.");
            var result = _context.Delivery.Where(x => x.Status == "Pending" && x.PromisedOn < asOf).ToList();
            var late = result.Select(x => new
            {
                deliveryId = x.DeliveryId,
                parcelDescription = x.Parcel.Description,
                customerName = x.Customer.FullName,
                promisedOn = x.PromisedOn,
                daysLate = asOf.DayNumber - x.PromisedOn.DayNumber,
                charge = DeliveryChargeCalculator.CalculateCharge(x.DistanceKm)
            }).OrderByDescending(x => x.daysLate).ToList();
            return Ok(late);
        }
    }
}
