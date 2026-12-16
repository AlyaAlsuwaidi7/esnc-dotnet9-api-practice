using System.Text.Json.Serialization;
namespace FalconCourier.Api.Models
{
    public class Parcel
    {
        public int ParcelId { get; set; }
        public int ZoneId { get; set; }
        public string Description { get; set; } = null!;
        public string Receiver { get; set; } = null!;
        public string TrackingCode { get; set; } = null!;
        public int WeightKg { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public virtual Zone? Zone { get; set; }
        public virtual ICollection<Delivery> Delivery { get; set; } = new List<Delivery>();
    }
}
