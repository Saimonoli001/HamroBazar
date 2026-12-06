using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Table("AIModelVersions")]
[Index("ModelName", "Version", Name = "UQ_AIModels_Name_Version", IsUnique = true)]
public partial class AimodelVersion
{
    [Key]
    [Column("ModelID")]
    public int ModelId { get; set; }

    [StringLength(150)]
    public string ModelName { get; set; } = null!;

    [StringLength(50)]
    public string ModelType { get; set; } = null!;

    [StringLength(50)]
    public string Version { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    [InverseProperty("Model")]
    public virtual ICollection<DemandForecast> DemandForecasts { get; set; } = new List<DemandForecast>();

    [InverseProperty("Model")]
    public virtual ICollection<QualityAssessment> QualityAssessments { get; set; } = new List<QualityAssessment>();

    [InverseProperty("Model")]
    public virtual ICollection<SeasonalRecommendation> SeasonalRecommendations { get; set; } = new List<SeasonalRecommendation>();

    [InverseProperty("Model")]
    public virtual ICollection<ShelfLifeEstimate> ShelfLifeEstimates { get; set; } = new List<ShelfLifeEstimate>();
}
