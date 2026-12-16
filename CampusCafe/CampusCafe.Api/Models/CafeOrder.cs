using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace CampusCafe.Api.Models
{
    public class CafeOrder
    {
        [Key]
        public int OrderId { get; set; }

        public int StudentId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateOnly PlacedOn { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "Pending";
        [JsonIgnore]
        public virtual Student? Student { get; set; }
        public virtual Product? Product { get; set; }
    }
}
