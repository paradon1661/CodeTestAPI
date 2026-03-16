using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Requests;

public class AddToCartRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
