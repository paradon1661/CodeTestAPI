namespace MyApi.DTOs.Responses;

public class LoginResponse
{
    public string AccessToken { get; set; } = default!;
    public DateTime ExpiresAtUtc { get; set; }
}