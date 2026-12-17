using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

// ==================== BOOKS (Minimal API) ====================
var books = app.MapGroup("/api/Books").WithTags("Books");

books.MapGet("/", async (AppDbContext db) =>
{
    var list = await db.Books
        .Include(b => b.Author)
        .Include(b => b.Genre)
        .Include(b => b.Shelf)
        .OrderBy(b => b.Id)
        .ToListAsync();
    return Results.Ok(list);
});

books.MapGet("/search", async (string? q, AppDbContext db) =>
{
    var query = db.Books
        .Include(b => b.Author)
        .Include(b => b.Genre)
        .Include(b => b.Shelf)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(q))
        query = query.Where(b => b.Title.ToLower().Contains(q.ToLower()));

    return Results.Ok(await query.OrderBy(b => b.Id).ToListAsync());
});

books.MapPost("/", async (Book book, AppDbContext db) =>
{
    db.Books.Add(book);
    await db.SaveChangesAsync();
    return Results.Ok(book);
});

// ==================== LOANS (Minimal API) ====================
var loans = app.MapGroup("/api/Loans").WithTags("Loans");

loans.MapGet("/", async (AppDbContext db) =>
    Results.Ok(await db.Loans.OrderBy(l => l.Id).ToListAsync()));

loans.MapPost("/issue", async (int bookId, int readerId, DateTime dueDate, AppDbContext db) =>
{
    var book = await db.Books.FindAsync(bookId);
    if (book == null) return Results.NotFound($"Книга ID={bookId} не найдена");

    var reader = await db.Readers.FindAsync(readerId);
    if (reader == null) return Results.NotFound($"Читатель ID={readerId} не найден");

    var active = await db.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnDate == null);
    if (active) return Results.BadRequest("Эта книга уже выдана и ещё не возвращена.");

    var loan = new Loan
    {
        BookId = bookId,
        ReaderId = readerId,
        IssueDate = DateTime.UtcNow.Date,
        DueDate = DateTime.SpecifyKind(dueDate.Date, DateTimeKind.Utc)
    };
    db.Loans.Add(loan);
    await db.SaveChangesAsync();
    return Results.Ok(loan);
});

loans.MapPost("/return", async (int loanId, AppDbContext db) =>
{
    var loan = await db.Loans.FindAsync(loanId);
    if (loan == null) return Results.NotFound($"Выдача ID={loanId} не найдена");

    loan.ReturnDate = DateTime.UtcNow.Date;
    await db.SaveChangesAsync();
    return Results.Ok(loan);
});

app.Run();
