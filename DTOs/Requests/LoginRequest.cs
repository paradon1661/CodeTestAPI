using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Requests;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = default!;
}