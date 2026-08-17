using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductTax")]
public partial class ProductTax
{
    [Key]
    public long ProductTaxId { get; set; }

    [Column("HSCode")]
    [StringLength(50)]
    [Unicode(false)]
    public string Hscode { get; set; } = null!;

    public long BiznessEventDetailSubEventId { get; set; }

    public long TaxId { get; set; }

    public bool Percentage { get; set; }

    public double Amount { get; set; }

    public bool Rebatable { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(50)]
    public string? ImpactAddDelete { get; set; }

    [StringLength(100)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? IsIncluded { get; set; }

    public long? BuyerId { get; set; }

    [ForeignKey("BiznessEventDetailSubEventId")]
    [InverseProperty("ProductTaxes")]
    public virtual BiznessEventDetailSubEvent BiznessEventDetailSubEvent { get; set; } = null!;

    [ForeignKey("BuyerId")]
    [InverseProperty("ProductTaxes")]
    public virtual Buyer? Buyer { get; set; }
}
