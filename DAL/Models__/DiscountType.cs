using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DiscountType")]
public partial class DiscountType
{
    [Key]
    public long DiscountTypeId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Code { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string IsDetail { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? IsInvoiceDiscount { get; set; }

    [InverseProperty("DiscountType")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("DiscountTypes")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("DiscountType")]
    public virtual ICollection<CompanyWeb> CompanyWebs { get; } = new List<CompanyWeb>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<DiscountAllAuthority> DiscountAllAuthorities { get; } = new List<DiscountAllAuthority>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<DiscountProductGroupBuyer> DiscountProductGroupBuyers { get; } = new List<DiscountProductGroupBuyer>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<DiscountTypeDetail> DiscountTypeDetails { get; } = new List<DiscountTypeDetail>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<DiscountUser> DiscountUsers { get; } = new List<DiscountUser>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<Discount> Discounts { get; } = new List<Discount>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<PpmBenefit> PpmBenefits { get; } = new List<PpmBenefit>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [InverseProperty("DiscountType")]
    public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; } = new List<SalesOrderDetail>();
}
