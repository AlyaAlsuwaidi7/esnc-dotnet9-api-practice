using System.Text.Json.Serialization;
namespace FalconCourier.Api.Models
{
    public class Delivery
    {
        public int DeliveryId { get; set; }
        public int ParcelId { get; set; }
        public int CustomerId { get; set; }
        public DateOnly PickedUpOn { get; set; }
        public DateOnly PromisedOn { get; set; }
        public DateOnly? DeliveredOn { get; set; }
        public int DistanceKm { get; set; }
        public decimal Charge { get; set; }
        public string Status { get; set; } = null!;
        [JsonIgnore]
        public virtual Parcel? Parcel { get; set; }
        public virtual Customer? Customer { get; set; }
    }
}
