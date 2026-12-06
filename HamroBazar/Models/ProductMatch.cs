using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

public partial class ProductMatch
{
    [Key]
    [Column("MatchID")]
    public int MatchId { get; set; }

    [Column("ForecastID")]
    public int? ForecastId { get; set; }

    [Column("DemandID")]
    public int? DemandId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column(TypeName = "decimal(6, 5)")]
    public decimal? MatchScore { get; set; }

    [StringLength(500)]
    public string? MatchReason { get; set; }

    [StringLength(20)]
    public string MatchStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    [ForeignKey("DemandId")]
    [InverseProperty("ProductMatches")]
    public virtual BuyerDemand? Demand { get; set; }

    [ForeignKey("ForecastId")]
    [InverseProperty("ProductMatches")]
    public virtual DemandForecast? Forecast { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductMatches")]
    public virtual Product Product { get; set; } = null!;
}
