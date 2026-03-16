namespace MyApi.Security.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(int userId, string email, string fullName);
}