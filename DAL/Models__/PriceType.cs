using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PriceType")]
public partial class PriceType
{
    [Key]
    public long PriceTypeId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string IsDetail { get; set; } = null!;

    public long CompanyId { get; set; }

    public double? IncreasePercent { get; set; }

    public double? DecreasePercent { get; set; }

    [InverseProperty("PriceType")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("PriceTypes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("PriceType")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("PriceType")]
    public virtual ICollection<CustomerDemandOrderDetail> CustomerDemandOrderDetails { get; } = new List<CustomerDemandOrderDetail>();

    [InverseProperty("PriceType")]
    public virtual ICollection<PriceAllAuthority> PriceAllAuthorities { get; } = new List<PriceAllAuthority>();

    [InverseProperty("PriceType")]
    public virtual ICollection<PriceProductGroupBuyer> PriceProductGroupBuyers { get; } = new List<PriceProductGroupBuyer>();

    [InverseProperty("PriceType")]
    public virtual ICollection<PriceTypeDetail> PriceTypeDetails { get; } = new List<PriceTypeDetail>();

    [InverseProperty("PriceType")]
    public virtual ICollection<PriceUser> PriceUsers { get; } = new List<PriceUser>();

    [InverseProperty("PriceType")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [InverseProperty("PriceType")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();

    [InverseProperty("DeclaredPriceType")]
    public virtual ICollection<TaxPriceConfiguration> TaxPriceConfigurations { get; } = new List<TaxPriceConfiguration>();
}
