using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockInTransitDetail")]
[Index("StockInTransitId", "ProductId", Name = "syjs")]
[Index("ProductId", Name = "ujui")]
[Index("StockInTransitDetailId", "StockInTransitId", "ProductId", Name = "yhth")]
public partial class StockInTransitDetail
{
    [Key]
    public Guid StockInTransitDetailId { get; set; }

    public Guid StockInTransitId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    public double ReceivedUnit { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("StockInTransitDetails")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("StockInTransitDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("StockInTransitId")]
    [InverseProperty("StockInTransitDetails")]
    public virtual StockInTransit StockInTransit { get; set; } = null!;

    [InverseProperty("StockInTransitDetail")]
    public virtual ICollection<StockInTransitSerial> StockInTransitSerials { get; } = new List<StockInTransitSerial>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("StockInTransitDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
