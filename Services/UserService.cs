using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs.Requests;
using MyApi.DTOs.Responses;
using MyApi.Entities;
using MyApi.Services.Interfaces;

namespace MyApi.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly ILogger<UserService> _logger;

    public UserService(AppDbContext db, ILogger<UserService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<UserResponse>> GetAllAsync()
    {
        return await _db.Users
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .Select(x => new UserResponse
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync();
    }

    public async Task<UserResponse?> GetByIdAsync(int id)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new UserResponse
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UserResponse?> GetByEmailAsync(string email)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(x => x.Email == email)
            .Select(x => new UserResponse
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        var exists = await _db.Users.AnyAsync(x => x.Email == request.Email);
        if (exists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        _logger.LogInformation("User created: {Email}", user.Email);

        return new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }
}