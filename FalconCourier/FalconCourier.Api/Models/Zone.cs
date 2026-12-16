using System.Text.Json.Serialization;
namespace FalconCourier.Api.Models
{
    public class Zone
    {
        public int ZoneId { get; set; }
        public string Name { get; set; } = null!;
        [JsonIgnore]
        public virtual ICollection<Parcel> Parcel { get; set; } = new List<Parcel>();
    }
}
