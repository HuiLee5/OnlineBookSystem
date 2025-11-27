using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStore.Models;
using OnlineBookStore.Services;

namespace OnlineBookStore.Pages;

public class IndexModel : PageModel
{
    private readonly IBookService _bookService;
    private readonly CartService _cartService;
    private readonly HttpClient _httpClient;

    public IndexModel(IBookService bookService, CartService cartService, HttpClient httpClient)
    {
        _bookService = bookService;
        _cartService = cartService;
        _httpClient = httpClient;
    }

    public List<Book> Books { get; set; } = new();
    public List<DTOs.BookDto> BestSellers { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchQuery { get; set; }

    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Console.WriteLine("Calling API...");
            // Consume API for Best Sellers
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            BestSellers = await _httpClient.GetFromJsonAsync<List<DTOs.BookDto>>($"{baseUrl}/api/book/bestsellers") ?? new List<DTOs.BookDto>();
            Console.WriteLine("Returned: " + BestSellers.Count);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"API Error: {ex.Message}";
            // Fallback to service if API fails, to keep the page working
            var books = await _bookService.GetBestSellersAsync();
            BestSellers = books.Select(b => new DTOs.BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                IsBestSeller = b.IsBestSeller
            }).ToList();
        }
        
        Books = await _bookService.SearchBooksAsync(SearchQuery ?? string.Empty);
    }

    public async Task<IActionResult> OnPostAddToCartAsync(int id)
    {
        var book = await _bookService.GetBookAsync(id);
        if (book != null)
        {
            _cartService.AddToCart(book);
            TempData["SuccessMessage"] = $"Added '{book.Title}' to cart!";
        }
        return RedirectToPage();
    }
}
