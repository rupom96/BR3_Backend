using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Discount")]
public partial class Discount
{
    [Key]
    public long DiscountId { get; set; }

    public long ProductId { get; set; }

    public long DiscountTypeId { get; set; }

    public double ProductDiscount { get; set; }

    public double CurrencyRate { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Discounts")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("DiscountNavigation")]
    public virtual ICollection<DiscountDetail> DiscountDetails { get; } = new List<DiscountDetail>();

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("Discounts")]
    public virtual DiscountType DiscountType { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("Discounts")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("Discounts")]
    public virtual Product Product { get; set; } = null!;
}
