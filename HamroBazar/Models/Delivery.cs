using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("OrderId", Name = "UQ__Deliveri__C3905BAE846DDDEE", IsUnique = true)]
public partial class Delivery
{
    [Key]
    [Column("DeliveryID")]
    public int DeliveryId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [StringLength(30)]
    public string DeliveryStatus { get; set; } = null!;

    [StringLength(150)]
    public string? DeliveryPersonName { get; set; }

    [StringLength(20)]
    public string? DeliveryPersonPhone { get; set; }

    [StringLength(100)]
    public string? TrackingReference { get; set; }

    public DateTime? DispatchedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    [StringLength(500)]
    public string? DeliveryNote { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("Delivery")]
    public virtual Order Order { get; set; } = null!;
}
