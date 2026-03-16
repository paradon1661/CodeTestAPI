namespace MyApi.DTOs.Responses;

public class UserResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime CreatedAtUtc { get; set; }
}