using System.Text.Json.Serialization;
namespace CampusCafe.Api.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        [JsonIgnore]
        public virtual Category? Category { get; set; }
        public virtual ICollection<CafeOrder> CafeOrder { get; set; } = new List<CafeOrder>();
    }
}
