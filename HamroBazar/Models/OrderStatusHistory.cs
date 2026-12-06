using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Table("OrderStatusHistory")]
public partial class OrderStatusHistory
{
    [Key]
    [Column("HistoryID")]
    public int HistoryId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [StringLength(30)]
    public string? PreviousStatus { get; set; }

    [StringLength(30)]
    public string NewStatus { get; set; } = null!;

    [Column("ChangedByUserID")]
    public int? ChangedByUserId { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    public DateTime ChangedAt { get; set; }

    [ForeignKey("ChangedByUserId")]
    [InverseProperty("OrderStatusHistories")]
    public virtual User? ChangedByUser { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderStatusHistories")]
    public virtual Order Order { get; set; } = null!;
}
