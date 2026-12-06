using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("UserId", Name = "UQ__BuyerPro__1788CCAD33E65DB2", IsUnique = true)]
public partial class BuyerProfile
{
    [Key]
    [Column("BuyerID")]
    public int BuyerId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(50)]
    public string? BuyerType { get; set; }

    [StringLength(150)]
    public string? BusinessName { get; set; }

    public DateTime CreatedAt { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<BuyerDemand> BuyerDemands { get; set; } = new List<BuyerDemand>();

    [InverseProperty("Buyer")]
    public virtual Cart? Cart { get; set; }

    [InverseProperty("Buyer")]
    public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

    [InverseProperty("Buyer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("UserId")]
    [InverseProperty("BuyerProfile")]
    public virtual User User { get; set; } = null!;
}
