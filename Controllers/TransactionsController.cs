
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLibrary.Api.Data;

namespace OnlineLibrary.Api.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    [Authorize(Roles = "Admin")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TransactionsController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _db.BorrowTransactions.OrderByDescending(t => t.BorrowDate).ToList();
            return Ok(list);
        }

        [HttpGet("overdue")]
        public IActionResult GetOverdue()
        {
            var now = DateTime.UtcNow;
            var overdue = _db.BorrowTransactions
                .Where(t => t.Status == "Borrowed" && t.BorrowDate.AddDays(2) < now)
                .OrderByDescending(t => t.BorrowDate)
                .ToList();
            return Ok(overdue);
        }
    }
}
