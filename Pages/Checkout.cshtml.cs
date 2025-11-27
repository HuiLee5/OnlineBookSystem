using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookStore.Services;

namespace OnlineBookStore.Pages;

public class CheckoutModel : PageModel
{
    private readonly CartService _cartService;

    public CheckoutModel(CartService cartService)
    {
        _cartService = cartService;
    }

    [BindProperty]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    public string Address { get; set; } = string.Empty;

    [BindProperty]
    public string? PromoCode { get; set; }

    public decimal Total { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalTotal { get; set; }

    public void OnGet()
    {
        CalculateTotals();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            CalculateTotals();
            return Page();
        }

        // Process order (mock)
        _cartService.Clear();

        return RedirectToPage("/PurchaseSuccess");
    }

    private void CalculateTotals()
    {
        Total = _cartService.GetTotal();
        Discount = 0;

        // Simple mock promo code logic
        if (PromoCode == "SAVE10")
        {
            Discount = Total * 0.10m;
        }

        FinalTotal = Total - Discount;
    }
}
