using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LedgerCombinedStock")]
[Index("Date", "ProductId", "LocationId", Name = "NonClusteredIndex-20150526-133623", IsDescending = new[] { true, false, false })]
[Index("LedgerCombinedStockId", "ProductId", "Date", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150531-134701")]
[Index("ProductId", "Date", Name = "NonClusteredIndex-20150531-134718")]
[Index("CompanyId", "Date", Name = "new-1")]
public partial class LedgerCombinedStock
{
    [Key]
    public long LedgerCombinedStockId { get; set; }

    public long ProductId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public double? Unit { get; set; }

    public double? Cost { get; set; }

    public long? UnitTypeId { get; set; }

    public long? LocationId { get; set; }

    public long? CompanyId { get; set; }

    public double? ReplacementStockUnit { get; set; }

    public double? BadStockUnit { get; set; }

    [Column("LIM")]
    public double? Lim { get; set; }

    public double? Arr { get; set; }

    public double? Apr { get; set; }

    [Column("CostRMA")]
    public double? CostRma { get; set; }

    public double? CostBad { get; set; }

    public double CurrencyRate { get; set; }

    [Column("LIMCost")]
    public double? Limcost { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("LedgerCombinedStocks")]
    public virtual Company? Company { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("LedgerCombinedStocks")]
    public virtual Location? Location { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("LedgerCombinedStocks")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("LedgerCombinedStocks")]
    public virtual UnitType? UnitType { get; set; }
}
