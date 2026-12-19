
using System.ComponentModel.DataAnnotations;

namespace HamroBazar.DTOs.Products;

public class CreateProductDto
{
    [Required]
    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal PricePerUnit { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal AvailableQuantity { get; set; }

    public DateOnly? HarvestDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    [StringLength(100)]
    public string? StorageType { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
