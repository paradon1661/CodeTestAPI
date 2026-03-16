using MyApi.DTOs.Requests;
using MyApi.DTOs.Responses;

namespace MyApi.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync();
    Task<ProductResponse?> GetByIdAsync(int id);
    Task<ProductResponse> CreateAsync(CreateProductRequest request);
    Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request);
    Task<ProductResponse> UpdateStockAsync(int id, UpdateStockRequest request);
    Task DeleteAsync(int id);
}
