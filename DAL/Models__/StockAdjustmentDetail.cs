using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockAdjustmentDetail")]
[Index("StockAdjustmentDetailId", "StockAdjustmentId", "ProductId", "UnitTypeId", "LocationId", Name = "NonClusteredIndex-20190212-113215")]
public partial class StockAdjustmentDetail
{
    [Key]
    public Guid StockAdjustmentDetailId { get; set; }

    public Guid StockAdjustmentId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("StockAdjustmentDetails")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("StockAdjustmentDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("StockAdjustmentDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("StockAdjustmentId")]
    [InverseProperty("StockAdjustmentDetails")]
    public virtual StockAdjustment StockAdjustment { get; set; } = null!;

    [InverseProperty("StockAdjustmentDetail")]
    public virtual ICollection<StockAdjustmentDetailSerial> StockAdjustmentDetailSerials { get; } = new List<StockAdjustmentDetailSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("StockAdjustmentDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
