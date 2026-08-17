using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Discount_ProductGroupBuyer")]
public partial class DiscountProductGroupBuyer
{
    [Key]
    public long DiscountProductGroupBuyerId { get; set; }

    public long DiscountTypeId { get; set; }

    public long ProductGroupId { get; set; }

    public long BuyerId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("DiscountProductGroupBuyers")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("DiscountProductGroupBuyers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("DiscountProductGroupBuyers")]
    public virtual DiscountType DiscountType { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("DiscountProductGroupBuyers")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
