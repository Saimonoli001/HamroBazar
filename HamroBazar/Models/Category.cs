using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("CategoryName", Name = "UQ__Categori__8517B2E0AD04326D", IsUnique = true)]
public partial class Category
{
    [Key]
    [Column("CategoryID")]
    public int CategoryId { get; set; }

    [StringLength(100)]
    public string CategoryName { get; set; } = null!;

    [StringLength(300)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Category")]
    public virtual ICollection<BuyerDemand> BuyerDemands { get; set; } = new List<BuyerDemand>();

    [InverseProperty("Category")]
    public virtual ICollection<DemandForecast> DemandForecasts { get; set; } = new List<DemandForecast>();

    [InverseProperty("Category")]
    public virtual ICollection<MarketPriceRecord> MarketPriceRecords { get; set; } = new List<MarketPriceRecord>();

    [InverseProperty("Category")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
