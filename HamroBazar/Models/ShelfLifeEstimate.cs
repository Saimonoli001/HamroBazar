using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("ProductId", "EstimatedAt", Name = "IX_ShelfLifeEstimates_Product_Date")]
public partial class ShelfLifeEstimate
{
    [Key]
    [Column("EstimateID")]
    public int EstimateId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column("ModelID")]
    public int ModelId { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? EstimatedRemainingDays { get; set; }

    [StringLength(20)]
    public string SpoilageRisk { get; set; } = null!;

    [StringLength(200)]
    public string? StorageCondition { get; set; }

    public string? InputDetails { get; set; }

    public DateTime EstimatedAt { get; set; }

    [ForeignKey("ModelId")]
    [InverseProperty("ShelfLifeEstimates")]
    public virtual AimodelVersion Model { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ShelfLifeEstimates")]
    public virtual Product Product { get; set; } = null!;
}
