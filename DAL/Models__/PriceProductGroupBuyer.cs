using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Price_ProductGroupBuyer")]
public partial class PriceProductGroupBuyer
{
    [Key]
    public long PriceProductGroupBuyerId { get; set; }

    public long PriceTypeId { get; set; }

    public long ProductGroupId { get; set; }

    public long BuyerId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("PriceProductGroupBuyers")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("PriceProductGroupBuyers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("PriceTypeId")]
    [InverseProperty("PriceProductGroupBuyers")]
    public virtual PriceType PriceType { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("PriceProductGroupBuyers")]
    public virtual ProductGroup ProductGroup { get; set; } = null!;
}
