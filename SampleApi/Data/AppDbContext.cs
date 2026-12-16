using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(e => {
            e.ToTable("authors");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.FullName).HasColumnName("full_name");
            e.Property(x => x.Country).HasColumnName("country");
        });

        modelBuilder.Entity<Genre>(e => {
            e.ToTable("genres");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Shelf>(e => {
            e.ToTable("shelves");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Room).HasColumnName("room");
            e.Property(x => x.Cabinet).HasColumnName("cabinet");
            e.Property(x => x.ShelfNumber).HasColumnName("shelf_number");
        });

        modelBuilder.Entity<Book>(e => {
            e.ToTable("books");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Title).HasColumnName("title");
            e.Property(x => x.AuthorId).HasColumnName("author_id");
            e.Property(x => x.GenreId).HasColumnName("genre_id");
            e.Property(x => x.ShelfId).HasColumnName("shelf_id");
            e.Property(x => x.Publisher).HasColumnName("publisher");
            e.Property(x => x.PublishYear).HasColumnName("publish_year");
            e.Property(x => x.Pages).HasColumnName("pages");
            e.Property(x => x.IsRead).HasColumnName("is_read");

            e.HasOne(b => b.Author).WithMany().HasForeignKey(b => b.AuthorId);
            e.HasOne(b => b.Genre).WithMany().HasForeignKey(b => b.GenreId);
            e.HasOne(b => b.Shelf).WithMany().HasForeignKey(b => b.ShelfId);
        });

        modelBuilder.Entity<Reader>(e => {
            e.ToTable("readers");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name");
            e.Property(x => x.Phone).HasColumnName("phone");
        });

        modelBuilder.Entity<Loan>(e => {
            e.ToTable("loans");
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.BookId).HasColumnName("book_id");
            e.Property(x => x.ReaderId).HasColumnName("reader_id");
            e.Property(x => x.IssueDate).HasColumnName("issue_date");
            e.Property(x => x.DueDate).HasColumnName("due_date");
            e.Property(x => x.ReturnDate).HasColumnName("return_date");

            e.HasOne(l => l.Book).WithMany().HasForeignKey(l => l.BookId);
            e.HasOne(l => l.Reader).WithMany().HasForeignKey(l => l.ReaderId);
        });
    }
}