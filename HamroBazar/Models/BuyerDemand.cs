using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

public partial class BuyerDemand
{
    [Key]
    [Column("DemandID")]
    public int DemandId { get; set; }

    [Column("BuyerID")]
    public int BuyerId { get; set; }

    [Column("CategoryID")]
    public int? CategoryId { get; set; }

    [StringLength(150)]
    public string ProductName { get; set; } = null!;

    [Column(TypeName = "decimal(12, 2)")]
    public decimal RequiredQuantity { get; set; }

    [StringLength(30)]
    public string Unit { get; set; } = null!;

    public DateOnly? RequiredByDate { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(20)]
    public string DemandStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerDemands")]
    public virtual BuyerProfile Buyer { get; set; } = null!;

    [ForeignKey("CategoryId")]
    [InverseProperty("BuyerDemands")]
    public virtual Category? Category { get; set; }

    [InverseProperty("Demand")]
    public virtual ICollection<ProductMatch> ProductMatches { get; set; } = new List<ProductMatch>();
}
