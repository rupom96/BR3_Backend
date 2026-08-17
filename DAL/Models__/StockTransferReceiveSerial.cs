using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferReceiveSerial")]
[Index("SerialNo", Name = "dfd")]
[Index("StockTransferReceiveSerialId", "StockTransferReceiveDetailId", "SerialNo", Name = "hj")]
[Index("StockTransferReceiveDetailId", Name = "rtyu")]
[Index("StockTransferReceiveSerialId", "SerialNo", Name = "ss")]
public partial class StockTransferReceiveSerial
{
    [Key]
    public Guid StockTransferReceiveSerialId { get; set; }

    public Guid StockTransferReceiveDetailId { get; set; }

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

    [ForeignKey("StockTransferReceiveDetailId")]
    [InverseProperty("StockTransferReceiveSerials")]
    public virtual StockTransferReceiveDetail StockTransferReceiveDetail { get; set; } = null!;
}
