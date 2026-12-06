using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("CategoryId", Name = "IX_Products_CategoryID")]
[Index("FarmerId", Name = "IX_Products_FarmerID")]
[Index("ListingStatus", Name = "IX_Products_ListingStatus")]
public partial class Product
{
    [Key]
    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column("FarmerID")]
    public int FarmerId { get; set; }

    [Column("CategoryID")]
    public int CategoryId { get; set; }

    [StringLength(150)]
    public string ProductName { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(30)]
    public string Unit { get; set; } = null!;

    [Column(TypeName = "decimal(12, 2)")]
    public decimal PricePerUnit { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal AvailableQuantity { get; set; }

    public DateOnly? HarvestDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    [StringLength(100)]
    public string? StorageType { get; set; }

    [StringLength(20)]
    public string ListingStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category Category { get; set; } = null!;

    [ForeignKey("FarmerId")]
    [InverseProperty("Products")]
    public virtual FarmerProfile Farmer { get; set; } = null!;

    [InverseProperty("Product")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductMatch> ProductMatches { get; set; } = new List<ProductMatch>();

    [InverseProperty("Product")]
    public virtual ICollection<QualityAssessment> QualityAssessments { get; set; } = new List<QualityAssessment>();

    [InverseProperty("Product")]
    public virtual ICollection<ShelfLifeEstimate> ShelfLifeEstimates { get; set; } = new List<ShelfLifeEstimate>();
}
