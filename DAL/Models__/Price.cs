using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Price")]
[Index("ProductId", "EnteredBy", "CompanyId", Name = "4dds")]
[Index("ProductId", "PriceTypeId", "CompanyId", "UnitTypeId", Name = "NonClusteredIndex-20150505-171441")]
[Index("PriceId", "ProductId", "PriceTypeId", "UnitTypeId", Name = "NonClusteredIndex-20150531-135316")]
[Index("PriceTypeId", "ProductPrice", Name = "NonClusteredIndex-20150531-135326")]
[Index("PriceId", "ProductId", Name = "NonClusteredIndex-20150531-135338")]
public partial class Price
{
    [Key]
    public long PriceId { get; set; }

    public long ProductId { get; set; }

    public long PriceTypeId { get; set; }

    public double ProductPrice { get; set; }

    public double CurrencyRate { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long CompanyId { get; set; }

    public long? UnitTypeId { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Prices")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("Prices")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Prices")]
    public virtual Location? Location { get; set; }

    [InverseProperty("PriceNavigation")]
    public virtual ICollection<PriceDetail> PriceDetails { get; } = new List<PriceDetail>();

    [ForeignKey("ProductId")]
    [InverseProperty("Prices")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("Prices")]
    public virtual UnitType? UnitType { get; set; }
}
