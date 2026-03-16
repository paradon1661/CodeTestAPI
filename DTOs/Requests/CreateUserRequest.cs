using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Requests;

public class CreateUserRequest
{
    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = default!;

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = default!;
}