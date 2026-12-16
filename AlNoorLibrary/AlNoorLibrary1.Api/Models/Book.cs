using System.Text.Json.Serialization;
namespace AlNoorLibrary1.Api.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public int TotalCopies { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public virtual Category? Category { get; set; }
        public virtual ICollection<Loan> Loan { get; set; } = new List<Loan>();

    }
}
