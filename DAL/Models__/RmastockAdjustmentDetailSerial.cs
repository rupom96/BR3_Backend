using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMAStockAdjustmentDetailSerial")]
public partial class RmastockAdjustmentDetailSerial
{
    [Key]
    [Column("RMAStockAdjustmentDetailSerialId")]
    public Guid RmastockAdjustmentDetailSerialId { get; set; }

    [Column("RMAStockAdjustmentDetailId")]
    public Guid RmastockAdjustmentDetailId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ManufacturingDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiryDate { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("RmastockAdjustmentDetailSerials")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("RmastockAdjustmentDetailId")]
    [InverseProperty("RmastockAdjustmentDetailSerials")]
    public virtual RmastockAdjustmentDetail RmastockAdjustmentDetail { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("RmastockAdjustmentDetailSerials")]
    public virtual UnitType UnitType { get; set; } = null!;
}
