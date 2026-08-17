using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BADStockAdjustmentDetailSerial")]
public partial class BadstockAdjustmentDetailSerial
{
    [Key]
    [Column("BADStockAdjustmentDetailSerialId")]
    public Guid BadstockAdjustmentDetailSerialId { get; set; }

    [Column("BADStockAdjustmentDetailId")]
    public Guid BadstockAdjustmentDetailId { get; set; }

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

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BadstockAdjustmentDetailId")]
    [InverseProperty("BadstockAdjustmentDetailSerials")]
    public virtual BadstockAdjustmentDetail BadstockAdjustmentDetail { get; set; } = null!;
}
