using MyApi.DTOs.Requests;
using MyApi.DTOs.Responses;

namespace MyApi.Services.Interfaces;

public interface IUserService
{
    Task<List<UserResponse>> GetAllAsync();
    Task<UserResponse?> GetByIdAsync(int id);
    Task<UserResponse?> GetByEmailAsync(string email);
    Task<UserResponse> CreateAsync(CreateUserRequest request);
}