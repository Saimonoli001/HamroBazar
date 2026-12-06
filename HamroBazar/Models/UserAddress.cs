using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

public partial class UserAddress
{
    [Key]
    [Column("AddressID")]
    public int AddressId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(50)]
    public string? AddressTitle { get; set; }

    [StringLength(150)]
    public string RecipientName { get; set; } = null!;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(100)]
    public string Province { get; set; } = null!;

    [StringLength(100)]
    public string District { get; set; } = null!;

    [StringLength(100)]
    public string? Municipality { get; set; }

    [StringLength(20)]
    public string? WardNumber { get; set; }

    [StringLength(300)]
    public string StreetAddress { get; set; } = null!;

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserAddresses")]
    public virtual User User { get; set; } = null!;
}
