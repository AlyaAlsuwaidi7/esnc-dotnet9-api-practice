using System.Text.Json.Serialization;
namespace CampusCafe.Api.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = null!;
        public string CardNumber { get; set; } = null!;
        public int Grade { get; set; }
        public decimal DiscountPercent { get; set; }
        [JsonIgnore]
        public virtual ICollection<CafeOrder> CafeOrder { get; set; } = new List<CafeOrder>();
    }
}
