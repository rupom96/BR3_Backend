using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferReceiveDetail")]
[Index("StockTransferReceiveDetailId", "StockTransferReceiveId", "ProductId", Name = "Sa")]
[Index("StockTransferReceiveId", Name = "grtg")]
[Index("ProductId", Name = "pidsr")]
[Index("StockTransferReceiveDetailId", "StockTransferReceiveId", Name = "sds")]
[Index("StockTransferReceiveDetailId", "StockTransferReceiveId", "ProductId", "UnitTypeId", Name = "ty")]
public partial class StockTransferReceiveDetail
{
    [Key]
    public Guid StockTransferReceiveDetailId { get; set; }

    public Guid StockTransferReceiveId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? StockInType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("StockTransferReceiveDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("StockTransferReceiveDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("StockTransferReceiveId")]
    [InverseProperty("StockTransferReceiveDetails")]
    public virtual StockTransferReceive StockTransferReceive { get; set; } = null!;

    [InverseProperty("StockTransferReceiveDetail")]
    public virtual ICollection<StockTransferReceiveSerial> StockTransferReceiveSerials { get; } = new List<StockTransferReceiveSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("StockTransferReceiveDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
