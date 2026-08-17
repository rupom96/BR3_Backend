using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMAStockAdjustmentDetail")]
public partial class RmastockAdjustmentDetail
{
    [Key]
    [Column("RMAStockAdjustmentDetailId")]
    public Guid RmastockAdjustmentDetailId { get; set; }

    [Column("RMAStockAdjustmentId")]
    public Guid RmastockAdjustmentId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double? Unit { get; set; }

    public double? Cost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AdjustmentType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("RmastockAdjustmentDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("RmastockAdjustmentDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RmastockAdjustmentId")]
    [InverseProperty("RmastockAdjustmentDetails")]
    public virtual RmastockAdjustment RmastockAdjustment { get; set; } = null!;

    [InverseProperty("RmastockAdjustmentDetail")]
    public virtual ICollection<RmastockAdjustmentDetailSerial> RmastockAdjustmentDetailSerials { get; } = new List<RmastockAdjustmentDetailSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("RmastockAdjustmentDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
