using System.Text.Json;
using OnlineBookStore.Models;

namespace OnlineBookStore.Services;

public class CartService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CartSessionKey = "CartItems";

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void AddToCart(Book book)
    {
        var items = GetItems();
        items.Add(book);
        SaveItems(items);
    }

    public List<Book> GetItems()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        var json = session?.GetString(CartSessionKey);
        return json == null ? new List<Book>() : JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
    }

    public void Clear()
    {
        _httpContextAccessor.HttpContext?.Session.Remove(CartSessionKey);
    }

    public decimal GetTotal()
    {
        return GetItems().Sum(b => b.Price);
    }

    public int GetCount()
    {
        return GetItems().Count;
    }

    private void SaveItems(List<Book> items)
    {
        var json = JsonSerializer.Serialize(items);
        _httpContextAccessor.HttpContext?.Session.SetString(CartSessionKey, json);
    }
}
