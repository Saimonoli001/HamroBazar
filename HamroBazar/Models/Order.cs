using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("BuyerId", Name = "IX_Orders_BuyerID")]
[Index("FarmerId", Name = "IX_Orders_FarmerID")]
[Index("OrderStatus", Name = "IX_Orders_OrderStatus")]
[Index("OrderNumber", Name = "UQ__Orders__CAC5E7438DD3BFC1", IsUnique = true)]
public partial class Order
{
    [Key]
    [Column("OrderID")]
    public int OrderId { get; set; }

    [StringLength(40)]
    public string OrderNumber { get; set; } = null!;

    [Column("BuyerID")]
    public int BuyerId { get; set; }

    [Column("FarmerID")]
    public int FarmerId { get; set; }

    [StringLength(30)]
    public string OrderStatus { get; set; } = null!;

    [Column(TypeName = "decimal(12, 2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal DeliveryFee { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal TotalAmount { get; set; }

    [StringLength(150)]
    public string RecipientName { get; set; } = null!;

    [StringLength(20)]
    public string RecipientPhone { get; set; } = null!;

    [StringLength(100)]
    public string DeliveryProvince { get; set; } = null!;

    [StringLength(100)]
    public string DeliveryDistrict { get; set; } = null!;

    [StringLength(100)]
    public string? DeliveryMunicipality { get; set; }

    [StringLength(20)]
    public string? DeliveryWard { get; set; }

    [StringLength(300)]
    public string DeliveryAddress { get; set; } = null!;

    [StringLength(500)]
    public string? BuyerNote { get; set; }

    public DateTime OrderedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Orders")]
    public virtual BuyerProfile Buyer { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual Delivery? Delivery { get; set; }

    [ForeignKey("FarmerId")]
    [InverseProperty("Orders")]
    public virtual FarmerProfile Farmer { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [InverseProperty("Order")]
    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    [InverseProperty("Order")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
