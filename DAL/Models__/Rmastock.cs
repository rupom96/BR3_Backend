using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMAStock")]
[Index("SerialNo", Name = "NonClusteredIndex-20150519-131205")]
[Index("CompanyId", "LocationId", "ProductId", Name = "sfr")]
public partial class Rmastock
{
    [Key]
    [Column("RMAStockId")]
    public Guid RmastockId { get; set; }

    public long ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public double Cost { get; set; }

    public double CurrencyRate { get; set; }

    public long EntryBy { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? StockInType { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Rmastocks")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("Rmastocks")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Rmastocks")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("Rmastocks")]
    public virtual Product Product { get; set; } = null!;
}
