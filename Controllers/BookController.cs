using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.DTOs;
using OnlineBookStore.Services;

namespace OnlineBookStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet("bestsellers")]
    public async Task<ActionResult<List<BookDto>>> GetBestSellers()
    {
        var books = await _bookService.GetBestSellersAsync();
        var bookDtos = books.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Price = b.Price,
            IsBestSeller = b.IsBestSeller
        }).ToList();

        return Ok(bookDtos);
    }
}
