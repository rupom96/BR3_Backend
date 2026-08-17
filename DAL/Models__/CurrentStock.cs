using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CurrentStock")]
[Index("CurrentStocktId", "ProductId", "UnitTypeId", "LocationId", "CompanyId", Name = "NonClusteredIndex-20190212-112839")]
[Index("ProductId", "CurrentStocktId", "UnitTypeId", "LocationId", "CompanyId", "CurrencyRate", "ProjectId", "StockInType", "PurchaseId", "OriginalDonumber", Name = "sndbd")]
public partial class CurrentStock
{
    [Key]
    public Guid CurrentStocktId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public double CurrencyRate { get; set; }

    public long ProjectId { get; set; }

    /// <summary>
    /// Purchase=P,Import=I,SalesReturn=R,Adjustment=A,Transfer=T
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? StockInType { get; set; }

    [StringLength(50)]
    public string? PurchaseId { get; set; }

    public long? SupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long StockTypeId { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(100)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? SalesOrderNo { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CurrentStocks")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CurrentStock")]
    public virtual ICollection<CurrentStockDetail> CurrentStockDetails { get; } = new List<CurrentStockDetail>();

    [ForeignKey("EntryBy")]
    [InverseProperty("CurrentStocks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CurrentStocks")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CurrentStocks")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("CurrentStocks")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("CurrentStocks")]
    public virtual UnitType UnitType { get; set; } = null!;
}
