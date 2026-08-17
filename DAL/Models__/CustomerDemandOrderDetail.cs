using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CustomerDemandOrderDetail")]
public partial class CustomerDemandOrderDetail
{
    [Key]
    public long CustomerDemandOrderDetailId { get; set; }

    public long CustomerDemandOrderId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double? QuantityApproved { get; set; }

    public long? QuantityApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? QuantityApprovalDate { get; set; }

    [StringLength(32)]
    [Unicode(false)]
    public string? OrderSlipNo { get; set; }

    public double Price { get; set; }

    public long PriceTypeId { get; set; }

    public long PriceTakenBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double Cost { get; set; }

    public double? SalesTax1 { get; set; }

    public double? SalesTax2 { get; set; }

    public double? SalesTax3 { get; set; }

    public double CurrencyRate { get; set; }

    [ForeignKey("CustomerDemandOrderId")]
    [InverseProperty("CustomerDemandOrderDetails")]
    public virtual CustomerDemandOrder CustomerDemandOrder { get; set; } = null!;

    [ForeignKey("PriceTakenBy")]
    [InverseProperty("CustomerDemandOrderDetails")]
    public virtual SecurityUser PriceTakenByNavigation { get; set; } = null!;

    [ForeignKey("PriceTypeId")]
    [InverseProperty("CustomerDemandOrderDetails")]
    public virtual PriceType PriceType { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CustomerDemandOrderDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("CustomerDemandOrderDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
