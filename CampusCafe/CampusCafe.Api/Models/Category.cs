using System.Text.Json.Serialization;
namespace CampusCafe.Api.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        [JsonIgnore]
        public virtual ICollection<Product> Product { get; set; } = new List<Product>();
    }
}
