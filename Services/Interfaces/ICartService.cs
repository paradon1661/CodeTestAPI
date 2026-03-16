using MyApi.DTOs.Requests;
using MyApi.DTOs.Responses;

namespace MyApi.Services.Interfaces;

public interface ICartService
{
    Task<CartResponse> GetCartAsync(int userId);
    Task<CartResponse> AddItemAsync(int userId, AddToCartRequest request);
    Task<CartResponse> RemoveItemAsync(int userId, int productId);
    Task ClearCartAsync(int userId);
}
