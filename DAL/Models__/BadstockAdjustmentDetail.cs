using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BADStockAdjustmentDetail")]
public partial class BadstockAdjustmentDetail
{
    [Key]
    [Column("BADStockAdjustmentDetailId")]
    public Guid BadstockAdjustmentDetailId { get; set; }

    [Column("BADStockAdjustmentId")]
    public Guid BadstockAdjustmentId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Unit { get; set; }

    public double Cost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AdjustmentType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("BadstockAdjustmentId")]
    [InverseProperty("BadstockAdjustmentDetails")]
    public virtual BadstockAdjustment BadstockAdjustment { get; set; } = null!;

    [InverseProperty("BadstockAdjustmentDetail")]
    public virtual ICollection<BadstockAdjustmentDetailSerial> BadstockAdjustmentDetailSerials { get; } = new List<BadstockAdjustmentDetailSerial>();

    [ForeignKey("EntryBy")]
    [InverseProperty("BadstockAdjustmentDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("BadstockAdjustmentDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("BadstockAdjustmentDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
