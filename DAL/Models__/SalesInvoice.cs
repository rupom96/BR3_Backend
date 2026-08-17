using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesInvoice")]
[Index("SalesInvoiceId", "UserId", "Date", "CompanyId", "LocationId", Name = "Ind")]
public partial class SalesInvoice
{
    [Key]
    public Guid SalesInvoiceId { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double TotalAmount { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column("DateOFEntry", TypeName = "datetime")]
    public DateTime DateOfentry { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public double? Discount { get; set; }

    public Guid? VoucherId { get; set; }

    public double? InvoiceDiscount { get; set; }

    public double? ProductDiscount { get; set; }

    public long? StockLocationId { get; set; }

    public double? Settled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullySettled { get; set; }

    public double? InvoiceWiseTotalOrderAmount { get; set; }

    [Column("TotalPPMCost")]
    public double? TotalPpmcost { get; set; }

    public double? TotalCharge { get; set; }

    public double? TotalTax { get; set; }

    public double? TotalBonusCost { get; set; }

    [Column("TotalPPMFreeProductCost")]
    public double? TotalPpmfreeProductCost { get; set; }

    public double PreviousDues { get; set; }

    public long? BuyerId { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("SalesInvoices")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("SalesInvoiceCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SalesInvoices")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SalesInvoiceLocations")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("IncurredOnInvoiceNoNavigation")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurredIncurredOnInvoiceNoNavigations { get; } = new List<PpmBenefitIncurred>();

    [InverseProperty("Invoice")]
    public virtual ICollection<PpmBenefitIncurred> PpmBenefitIncurredInvoices { get; } = new List<PpmBenefitIncurred>();

    [InverseProperty("SalesInvoice")]
    public virtual ICollection<SalesInvoiceDetail> SalesInvoiceDetails { get; } = new List<SalesInvoiceDetail>();

    [ForeignKey("StockLocationId")]
    [InverseProperty("SalesInvoiceStockLocations")]
    public virtual Location? StockLocation { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SalesInvoiceUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
