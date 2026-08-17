using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanStock")]
public partial class ChallanStock
{
    [Key]
    public long ChallanStockId { get; set; }

    public long ChallanOrderDetailId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public double CurrencyRate { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("ChallanOrderDetailId")]
    [InverseProperty("ChallanStocks")]
    public virtual ChallanOrderDetail ChallanOrderDetail { get; set; } = null!;

    [InverseProperty("ChallanStock")]
    public virtual ICollection<ChallanStockDetail> ChallanStockDetails { get; } = new List<ChallanStockDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("ChallanStocks")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("ChallanStocks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ChallanStocks")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ChallanStocks")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ChallanStocks")]
    public virtual UnitType UnitType { get; set; } = null!;
}
