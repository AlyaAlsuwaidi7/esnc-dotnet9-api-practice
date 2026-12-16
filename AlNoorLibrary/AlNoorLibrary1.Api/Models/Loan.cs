using System.Text.Json.Serialization;

namespace AlNoorLibrary1.Api.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateOnly BorrowedOn { get; set; }
        public DateOnly DueOn { get; set; }
        public DateOnly? ReturnedOn { get; set; }
        public decimal LateFee { get; set; }
        public string Status { get; set; } = null!;
        [JsonIgnore]
        public virtual Book? Book { get; set; }
        public virtual Member? Member { get; set; }
    }
}
