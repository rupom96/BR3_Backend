using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockInTransitSerial")]
[Index("StockInTransitDetailId", Name = "ddss")]
[Index("StockInTransitSerialId", "StockInTransitDetailId", "SerialNo", Name = "djdd")]
[Index("StockInTransitDetailId", "SerialNo", Name = "dsfv")]
[Index("SerialNo", Name = "dssed")]
public partial class StockInTransitSerial
{
    [Key]
    public Guid StockInTransitSerialId { get; set; }

    public Guid StockInTransitDetailId { get; set; }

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

    [ForeignKey("StockInTransitDetailId")]
    [InverseProperty("StockInTransitSerials")]
    public virtual StockInTransitDetail StockInTransitDetail { get; set; } = null!;
}
