using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesInvoiceDetail")]
public partial class SalesInvoiceDetail
{
    [Key]
    public Guid SalesInvoiceDetailId { get; set; }

    public Guid SalesInvoiceId { get; set; }

    public Guid SalesOrderDetailId { get; set; }

    public long? ChallanOrderDetailId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? BuyerId { get; set; }

    public double? Discount { get; set; }

    public double? Price { get; set; }

    public long? PriceTypeId { get; set; }

    public long? DiscountTypeId { get; set; }

    [Column("PPMCostTotal")]
    public double? PpmcostTotal { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("ChallanOrderDetailId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual ChallanOrderDetail? ChallanOrderDetail { get; set; }

    [ForeignKey("DiscountTypeId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual DiscountType? DiscountType { get; set; }

    [ForeignKey("PriceTypeId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual PriceType? PriceType { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesInvoiceId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual SalesInvoice SalesInvoice { get; set; } = null!;

    [InverseProperty("SalesInvoiceDetail")]
    public virtual ICollection<SalesOrderCharge> SalesOrderCharges { get; } = new List<SalesOrderCharge>();

    [ForeignKey("SalesOrderDetailId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual SalesOrderDetail SalesOrderDetail { get; set; } = null!;

    [InverseProperty("SalesInvoiceDetail")]
    public virtual ICollection<SalesOrderDetailTax> SalesOrderDetailTaxes { get; } = new List<SalesOrderDetailTax>();

    [ForeignKey("UnitTypeId")]
    [InverseProperty("SalesInvoiceDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
