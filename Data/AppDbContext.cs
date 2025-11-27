using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Models;

namespace OnlineBookStore.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed some data
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 10.99m, IsBestSeller = true },
            new Book { Id = 2, Title = "1984", Author = "George Orwell", Price = 8.99m, IsBestSeller = true },
            new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 12.50m, IsBestSeller = false },
            new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", Price = 9.99m, IsBestSeller = false },
            new Book { Id = 5, Title = "The Catcher in the Rye", Author = "J.D. Salinger", Price = 11.00m, IsBestSeller = true }
        );
    }
}
