using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Tax_PriceConfiguration")]
public partial class TaxPriceConfiguration
{
    [Key]
    public Guid TaxPriceConfigurationId { get; set; }

    public long? DeclaredPriceTypeId { get; set; }

    public bool? TaxIncludedWithPrice { get; set; }

    public bool? TaxOnHigherPrice { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TaxPriceConfigurations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DeclaredPriceTypeId")]
    [InverseProperty("TaxPriceConfigurations")]
    public virtual PriceType? DeclaredPriceType { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("TaxPriceConfigurations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
