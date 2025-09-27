
namespace OnlineLibrary.Api.Models
{
    public class BorrowTransaction
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "Borrowed"; // Borrowed | Returned | Overdue
    }
}
