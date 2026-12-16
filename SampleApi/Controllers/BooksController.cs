using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;
    public BooksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Shelf)
            .OrderBy(b => b.Id)
            .ToListAsync();
        return Ok(books);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q)
    {
        var query = _db.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Shelf)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(b => b.Title.ToLower().Contains(q.ToLower()));

        return Ok(await query.OrderBy(b => b.Id).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return Ok(book);
    }
}