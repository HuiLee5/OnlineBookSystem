using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStore.Models;
using OnlineBookStore.Services;

namespace OnlineBookStore.Pages;

public class CartModel : PageModel
{
    private readonly CartService _cartService;

    public CartModel(CartService cartService)
    {
        _cartService = cartService;
    }

    public List<Book> CartItems { get; set; } = new();
    public decimal Total { get; set; }

    public void OnGet()
    {
        CartItems = _cartService.GetItems();
        Total = _cartService.GetTotal();
    }

    public IActionResult OnPostClear()
    {
        _cartService.Clear();
        return RedirectToPage();
    }
}
