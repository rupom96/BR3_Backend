using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BadStock")]
public partial class BadStock
{
    [Key]
    public Guid BadStockId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? StockInType { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? TransferId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [InverseProperty("BadStock")]
    public virtual ICollection<BadStockDetail> BadStockDetails { get; } = new List<BadStockDetail>();

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("BadStocks")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BadStocks")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BadStocks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("BadStocks")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("BadStocks")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("BadStocks")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("BadStocks")]
    public virtual UnitType UnitType { get; set; } = null!;
}
