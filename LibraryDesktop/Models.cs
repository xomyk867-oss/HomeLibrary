namespace LibraryDesktop.Models;

public class AuthorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Country { get; set; }
}

public class GenreDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public AuthorDto? Author { get; set; }
    public GenreDto? Genre { get; set; }
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public int? Pages { get; set; }
    public bool IsRead { get; set; }
}

public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int ReaderId { get; set; }
    public string? IssueDate { get; set; }
    public string? DueDate { get; set; }
    public string? ReturnDate { get; set; }
}