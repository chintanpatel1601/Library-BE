
namespace OnlineLibrary.Api.Dtos
{
    public class AddBookRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FilePath { get; set; }
    }

    public class BorrowRequest
    {
        public int UserId { get; set; }
        public int BookId { get; set; }
    }

    public class ReturnRequest
    {
        public int TransactionId { get; set; }
    }
}
