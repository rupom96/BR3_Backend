using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProductGroup_Tax")]
public partial class ProductGroupTax
{
    [Key]
    public long ProductGroupTaxId { get; set; }

    public long GroupId { get; set; }

    public double? SalesTax1 { get; set; }

    public double? SalesTax2 { get; set; }

    public double? SalesTax3 { get; set; }

    public double? PurchaseTax1 { get; set; }

    public double? PurchaseTax2 { get; set; }

    public double? PurchaseTax3 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductGroupTaxes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("GroupId")]
    [InverseProperty("ProductGroupTaxes")]
    public virtual ProductGroup Group { get; set; } = null!;
}
