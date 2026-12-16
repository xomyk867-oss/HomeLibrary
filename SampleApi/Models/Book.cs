namespace LibraryApi.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public int ShelfId { get; set; }
    public Shelf? Shelf { get; set; }
    public string? Publisher { get; set; }
    public int PublishYear { get; set; }
    public int Pages { get; set; }
    public bool IsRead { get; set; }
}