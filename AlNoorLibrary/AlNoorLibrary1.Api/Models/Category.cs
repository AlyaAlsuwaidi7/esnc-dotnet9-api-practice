using System.Text.Json.Serialization;

namespace AlNoorLibrary1.Api.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        [JsonIgnore]
        public virtual ICollection<Book> Book { get; set; } = new List<Book>();

    }
}
