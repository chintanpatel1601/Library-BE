
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Api.Data;
using OnlineLibrary.Api.Dtos;
using OnlineLibrary.Api.Models;

namespace OnlineLibrary.Api.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksController(AppDbContext db) => _db = db;

        // Admin: Add book
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] AddBookRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Author))
                return BadRequest("Title and Author are required");

            var book = new Book
            {
                Title = req.Title,
                Author = req.Author,
                Description = req.Description,
                FilePath = req.FilePath
            };
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return Ok(book);
        }

        [Authorize] // Any logged-in user
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Books.ToListAsync());

        [Authorize] // Any logged-in user
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable()
        {
            var borrowedIds = _db.BorrowTransactions
                .Where(t => t.Status == "Borrowed")
                .Select(t => t.BookId);
            var available = await _db.Books.Where(b => !borrowedIds.Contains(b.BookId)).ToListAsync();
            return Ok(available);
        }

        [Authorize(Roles = "User,Admin")]
        [HttpPost("borrow")]
        public async Task<IActionResult> Borrow([FromBody] BorrowRequest req)
        {
            // Max 2 active borrows per user
            var active = await _db.BorrowTransactions.CountAsync(t => t.UserId == req.UserId && t.Status == "Borrowed");
            if (active >= 2) return BadRequest("Max 2 active borrows allowed");

            // Book must be available
            var bookBorrowed = await _db.BorrowTransactions.AnyAsync(t => t.BookId == req.BookId && t.Status == "Borrowed");
            if (bookBorrowed) return BadRequest("Book already borrowed");

            var trx = new BorrowTransaction
            {
                UserId = req.UserId,
                BookId = req.BookId,
                BorrowDate = DateTime.UtcNow,
                Status = "Borrowed"
            };
            _db.BorrowTransactions.Add(trx);
            await _db.SaveChangesAsync();
            return Ok(trx);
        }

        [Authorize(Roles = "User,Admin")]
        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook([FromBody] ReturnRequest req)
        {
            var trx = await _db.BorrowTransactions.FirstOrDefaultAsync(t => t.TransactionId == req.TransactionId);
            if (trx is null) return NotFound("Transaction not found");
            if (trx.Status != "Borrowed") return BadRequest("Transaction already closed");

            trx.ReturnDate = DateTime.UtcNow;
            trx.Status = "Returned";
            await _db.SaveChangesAsync();
            return Ok(trx);
        }

        [Authorize]
        [HttpGet("borrowed/{userId:int}")]
        public async Task<IActionResult> GetUserBorrowed(int userId)
        {
            var list = await _db.BorrowTransactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.BorrowDate)
                .ToListAsync();
            return Ok(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book is null) return NotFound();
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
