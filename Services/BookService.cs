using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data;
using OnlineBookStore.Models;

namespace OnlineBookStore.Services;

public interface IBookService
{
    Task<List<Book>> GetBooksAsync();
    Task<List<Book>> GetBestSellersAsync();
    Task<List<Book>> SearchBooksAsync(string query);
    Task<Book?> GetBookAsync(int id);
}

public class BookService : IBookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<List<Book>> GetBestSellersAsync()
    {
        return await _context.Books.Where(b => b.IsBestSeller).ToListAsync();
    }

    public async Task<List<Book>> SearchBooksAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetBooksAsync();
        }

        return await _context.Books
            .Where(b => b.Title.Contains(query) || b.Author.Contains(query))
            .ToListAsync();
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        return await _context.Books.FindAsync(id);
    }
}
