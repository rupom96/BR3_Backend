using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransferStock")]
[Index("ProjectId", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150531-141217")]
public partial class TransferStock
{
    [Key]
    public Guid TransferStockId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string TransferInvoiceNo { get; set; } = null!;

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    /// <summary>
    /// Current = C,
    /// 
    /// Bad Stock = B,
    /// 
    /// RMA Stock = R,
    /// 
    /// LIM Stock = L
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string StockInType { get; set; } = null!;

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TransferStocks")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("TransferStocks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("TransferStocks")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("TransferStocks")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("TransferStocks")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("TransferStock")]
    public virtual ICollection<TransferStockDetail> TransferStockDetails { get; } = new List<TransferStockDetail>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("TransferStocks")]
    public virtual UnitType UnitType { get; set; } = null!;
}
