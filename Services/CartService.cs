using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs.Requests;
using MyApi.DTOs.Responses;
using MyApi.Entities;
using MyApi.Services.Interfaces;

namespace MyApi.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _db;

    public CartService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CartResponse> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        return ToResponse(cart);
    }

    public async Task<CartResponse> AddItemAsync(int userId, AddToCartRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId)
            ?? throw new InvalidOperationException("Product not found.");

        if (product.StockQuantity < request.Quantity)
            throw new InvalidOperationException("Insufficient stock.");

        var cart = await GetOrCreateCartAsync(userId);

        var existing = cart.Items.FirstOrDefault(x => x.ProductId == request.ProductId);
        if (existing is not null)
        {
            existing.Quantity += request.Quantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }

        await _db.SaveChangesAsync();

        // Reload cart with latest data
        var updatedCart = await _db.Carts
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstAsync(x => x.Id == cart.Id);

        return ToResponse(updatedCart);
    }

    public async Task<CartResponse> RemoveItemAsync(int userId, int productId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        var item = cart.Items.FirstOrDefault(x => x.ProductId == productId)
            ?? throw new InvalidOperationException("Item not found in cart.");

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();

        cart.Items.Remove(item);
        return ToResponse(cart);
    }

    public async Task ClearCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _db.Carts
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
        }

        return cart;
    }

    private static CartResponse ToResponse(Cart cart) => new()
    {
        Id = cart.Id,
        UserId = cart.UserId,
        Items = cart.Items.Select(i => new CartItemResponse
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? "",
            Price = i.Product?.Price ?? 0,
            Quantity = i.Quantity
        }).ToList()
    };
}
