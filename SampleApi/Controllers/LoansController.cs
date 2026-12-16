using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly AppDbContext _db;
    public LoansController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Loans.OrderBy(l => l.Id).ToListAsync());

    [HttpPost("issue")]
    public async Task<IActionResult> Issue([FromQuery] int bookId, [FromQuery] int readerId, [FromQuery] DateTime dueDate)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book == null) return NotFound($"Книга ID={bookId} не найдена");

        var reader = await _db.Readers.FindAsync(readerId);
        if (reader == null) return NotFound($"Читатель ID={readerId} не найден");

        var active = await _db.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnDate == null);
        if (active) return BadRequest("Эта книга уже выдана и ещё не возвращена.");

        var loan = new Loan
        {
            BookId = bookId,
            ReaderId = readerId,
            IssueDate = DateTime.UtcNow.Date,
            DueDate = DateTime.SpecifyKind(dueDate.Date, DateTimeKind.Utc)
        };
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        return Ok(loan);
    }

    [HttpPost("return")]
    public async Task<IActionResult> Return([FromQuery] int loanId)
    {
        var loan = await _db.Loans.FindAsync(loanId);
        if (loan == null) return NotFound($"Выдача ID={loanId} не найдена");

        loan.ReturnDate = DateTime.UtcNow.Date;
        await _db.SaveChangesAsync();
        return Ok(loan);
    }
}