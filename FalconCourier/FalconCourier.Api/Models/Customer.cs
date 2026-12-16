using System.Text.Json.Serialization;
namespace FalconCourier.Api.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly JoinedOn { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public virtual ICollection<Delivery> Delivery { get; set; } = new List<Delivery>();
    }
}
