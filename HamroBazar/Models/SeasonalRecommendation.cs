using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

public partial class SeasonalRecommendation
{
    [Key]
    [Column("RecommendationID")]
    public int RecommendationId { get; set; }

    [Column("ModelID")]
    public int ModelId { get; set; }

    [StringLength(150)]
    public string ProductName { get; set; } = null!;

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(50)]
    public string Season { get; set; } = null!;

    [StringLength(100)]
    public string? RecommendedPlantingPeriod { get; set; }

    [StringLength(100)]
    public string? RecommendedHarvestPeriod { get; set; }

    [StringLength(1000)]
    public string? RecommendationReason { get; set; }

    [StringLength(20)]
    public string? ExpectedDemandLevel { get; set; }

    public DateTime GeneratedAt { get; set; }

    [ForeignKey("ModelId")]
    [InverseProperty("SeasonalRecommendations")]
    public virtual AimodelVersion Model { get; set; } = null!;
}
