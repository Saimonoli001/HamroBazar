using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("UserId", Name = "UQ__FarmerPr__1788CCAD1444877D", IsUnique = true)]
public partial class FarmerProfile
{
    [Key]
    [Column("FarmerID")]
    public int FarmerId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(150)]
    public string? FarmName { get; set; }

    [StringLength(300)]
    public string? FarmAddress { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(100)]
    public string? Province { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(20)]
    public string VerificationStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    [InverseProperty("Farmer")]
    public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

    [InverseProperty("Farmer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [InverseProperty("Farmer")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    [ForeignKey("UserId")]
    [InverseProperty("FarmerProfile")]
    public virtual User User { get; set; } = null!;
}
