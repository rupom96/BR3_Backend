using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LIMStock")]
[Index("LimstockNo", Name = "lll")]
[Index("ProductId", Name = "yyyyu")]
public partial class Limstock
{
    [Key]
    [Column("LIMStockId")]
    public Guid LimstockId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long Project { get; set; }

    [Column("LIMStockNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string? LimstockNo { get; set; }

    public long ProductId { get; set; }

    public double Unit { get; set; }

    public long UnitTypeId { get; set; }

    public double Cost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? StockInType { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PartShipmentNo { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("Limstocks")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("Limstocks")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("Limstocks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Limstocks")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("Limstocks")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("Project")]
    [InverseProperty("Limstocks")]
    public virtual Project ProjectNavigation { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("Limstocks")]
    public virtual UnitType UnitType { get; set; } = null!;
}
