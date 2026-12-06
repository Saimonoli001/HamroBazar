using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("ProductId", "AssessedAt", Name = "IX_QualityAssessments_Product_Date")]
public partial class QualityAssessment
{
    [Key]
    [Column("AssessmentID")]
    public int AssessmentId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column("ModelID")]
    public int ModelId { get; set; }

    [Column("AssessedByUserID")]
    public int? AssessedByUserId { get; set; }

    [StringLength(500)]
    public string ImageUrl { get; set; } = null!;

    [StringLength(10)]
    public string PredictedGrade { get; set; } = null!;

    [Column(TypeName = "decimal(6, 5)")]
    public decimal? ConfidenceScore { get; set; }

    public string? PredictionDetails { get; set; }

    public DateTime AssessedAt { get; set; }

    [ForeignKey("AssessedByUserId")]
    [InverseProperty("QualityAssessments")]
    public virtual User? AssessedByUser { get; set; }

    [ForeignKey("ModelId")]
    [InverseProperty("QualityAssessments")]
    public virtual AimodelVersion Model { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("QualityAssessments")]
    public virtual Product Product { get; set; } = null!;
}
