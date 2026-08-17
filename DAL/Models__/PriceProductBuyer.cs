using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Price_ProductBuyer")]
public partial class PriceProductBuyer
{
    [Key]
    public long PriceProductBuyerId { get; set; }

    public long Productid { get; set; }

    public long UnitTypeId { get; set; }

    public long? PriceTypeId { get; set; }

    public long? Buyerid { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Price { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? LastPrice { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EffectiveDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("Buyerid")]
    [InverseProperty("PriceProductBuyers")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PriceProductBuyers")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("PriceProductBuyers")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("PriceProductBuyers")]
    public virtual Location? Location { get; set; }

    [ForeignKey("Productid")]
    [InverseProperty("PriceProductBuyers")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PriceProductBuyers")]
    public virtual UnitType UnitType { get; set; } = null!;
}
