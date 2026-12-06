using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

public partial class DemandForecast
{
    [Key]
    [Column("ForecastID")]
    public int ForecastId { get; set; }

    [Column("ModelID")]
    public int ModelId { get; set; }

    [Column("CategoryID")]
    public int? CategoryId { get; set; }

    [StringLength(150)]
    public string ProductName { get; set; } = null!;

    [StringLength(100)]
    public string? District { get; set; }

    public DateOnly ForecastPeriodStart { get; set; }

    public DateOnly ForecastPeriodEnd { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal PredictedDemand { get; set; }

    [StringLength(30)]
    public string Unit { get; set; } = null!;

    [Column(TypeName = "decimal(6, 5)")]
    public decimal? ConfidenceScore { get; set; }

    public DateTime GeneratedAt { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("DemandForecasts")]
    public virtual Category? Category { get; set; }

    [ForeignKey("ModelId")]
    [InverseProperty("DemandForecasts")]
    public virtual AimodelVersion Model { get; set; } = null!;

    [InverseProperty("Forecast")]
    public virtual ICollection<ProductMatch> ProductMatches { get; set; } = new List<ProductMatch>();
}
