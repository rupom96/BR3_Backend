using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Warranty")]
[Index("ProductId", "WarrantyMonths", Name = "PWR")]
public partial class ProductWarranty
{
    [Key]
    public long ProductWarrantyId { get; set; }

    public long ProductId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string LifetimeWarranty { get; set; } = null!;

    public double WarrantyMonths { get; set; }

    public double? ServiceWarrantyMonths { get; set; }

    public double? AdditionalWarranty { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductWarranties")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductWarranties")]
    public virtual Product Product { get; set; } = null!;
}
