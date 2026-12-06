using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("ProductName", "RecordedDate", Name = "IX_MarketPriceRecords_Product_Date")]
public partial class MarketPriceRecord
{
    [Key]
    [Column("MarketPriceID")]
    public int MarketPriceId { get; set; }

    [Column("CategoryID")]
    public int? CategoryId { get; set; }

    [StringLength(150)]
    public string ProductName { get; set; } = null!;

    [StringLength(150)]
    public string? MarketName { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? MinimumPrice { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? MaximumPrice { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? AveragePrice { get; set; }

    [StringLength(30)]
    public string Unit { get; set; } = null!;

    public DateOnly RecordedDate { get; set; }

    [StringLength(200)]
    public string? DataSource { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("MarketPriceRecords")]
    public virtual Category? Category { get; set; }
}
