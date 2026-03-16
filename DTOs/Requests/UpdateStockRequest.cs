using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Requests;

public class UpdateStockRequest
{
    [Required]
    public int Quantity { get; set; }  // บวก = เพิ่ม, ลบ = ลด
}
