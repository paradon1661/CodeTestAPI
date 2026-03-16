using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs.Requests;
using MyApi.DTOs.Responses;
using MyApi.Entities;
using MyApi.Services.Interfaces;

namespace MyApi.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductResponse>> GetAllAsync()
    {
        return await _db.Products
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .Select(x => ToResponse(x))
            .ToListAsync();
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => ToResponse(x))
            .FirstOrDefaultAsync();
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return ToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _db.Products.FindAsync(id)
            ?? throw new InvalidOperationException("Product not found.");

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        await _db.SaveChangesAsync();
        return ToResponse(product);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id)
            ?? throw new InvalidOperationException("Product not found.");

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
    }

    public async Task<ProductResponse> UpdateStockAsync(int id, UpdateStockRequest request)
    {
        var product = await _db.Products.FindAsync(id)
            ?? throw new InvalidOperationException("Product not found.");

        var newStock = product.StockQuantity + request.Quantity;
        if (newStock < 0)
            throw new InvalidOperationException("Insufficient stock.");

        product.StockQuantity = newStock;
        await _db.SaveChangesAsync();

        return ToResponse(product);
    }

    private static ProductResponse ToResponse(Product x) => new()
    {
        Id = x.Id,
        Name = x.Name,
        Description = x.Description,
        Price = x.Price,
        StockQuantity = x.StockQuantity,
        CreatedAtUtc = x.CreatedAtUtc
    };
}
