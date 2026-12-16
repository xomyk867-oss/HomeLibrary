namespace LibraryApi.Models;

public class Shelf
{
    public int Id { get; set; }
    public string Room { get; set; } = "";
    public int Cabinet { get; set; }
    public int ShelfNumber { get; set; }
}