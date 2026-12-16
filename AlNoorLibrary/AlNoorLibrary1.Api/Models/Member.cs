using System.Text.Json.Serialization;
namespace AlNoorLibrary1.Api.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Grade { get; set; }
        public DateOnly JoinedOn { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public virtual ICollection<Loan> Loan { get; set; } = new List<Loan>();
    }
}
