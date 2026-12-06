using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("SettingKey", Name = "UQ__SystemSe__01E719AD8328D1AF", IsUnique = true)]
public partial class SystemSetting
{
    [Key]
    [Column("SettingID")]
    public int SettingId { get; set; }

    [StringLength(100)]
    public string SettingKey { get; set; } = null!;

    [StringLength(500)]
    public string? SettingValue { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; }
}
