using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockAdjustmentDetailSerial")]
[Index("SerialNo", "StockAdjustmentDetailSerialId", "StockAdjustmentDetailId", Name = "IND")]
public partial class StockAdjustmentDetailSerial
{
    [Key]
    public Guid StockAdjustmentDetailSerialId { get; set; }

    public Guid StockAdjustmentDetailId { get; set; }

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

    [ForeignKey("StockAdjustmentDetailId")]
    [InverseProperty("StockAdjustmentDetailSerials")]
    public virtual StockAdjustmentDetail StockAdjustmentDetail { get; set; } = null!;
}
