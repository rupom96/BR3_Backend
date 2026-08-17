using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PInvoiceExport")]
public partial class PinvoiceExport
{
    [Key]
    [Column("PInvoiceExportId")]
    public long PinvoiceExportId { get; set; }

    public long BuyerId { get; set; }

    public long? B2bBuyerId { get; set; }

    [Column("PInvoiceNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string PinvoiceNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long? PaymentModeId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ShipmentMode { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? PriceStyle { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PartialShipment { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long EmployeeId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? DeliveryTo { get; set; }

    [Column("PSI")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Psi { get; set; }

    public long? PortOfLoadingId { get; set; }

    public long? PortOfDischargeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EstShipmentDate { get; set; }

    [Unicode(false)]
    public string? TermsAndCondition { get; set; }

    [Unicode(false)]
    public string? PaymentTerms { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal ExchangeRate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double TotalAmout { get; set; }

    public double? Discount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DiscountType { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PinvoiceExportApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("B2bBuyerId")]
    [InverseProperty("PinvoiceExportB2bBuyers")]
    public virtual Buyer? B2bBuyer { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("PinvoiceExports")]
    public virtual BiznessEventTypeDetail BiznessEventType { get; set; } = null!;

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("PinvoiceExports")]
    public virtual BiznessEventType BiznessEventTypeNavigation { get; set; } = null!;

    [ForeignKey("BuyerId")]
    [InverseProperty("PinvoiceExportBuyers")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("PinvoiceExportCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PinvoiceExports")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("PinvoiceExports")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("PinvoiceExportEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("PinvoiceExports")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PaymentModeId")]
    [InverseProperty("PinvoiceExports")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [InverseProperty("PinvoiceExport")]
    public virtual ICollection<PinvoiceExportAdditional> PinvoiceExportAdditionals { get; } = new List<PinvoiceExportAdditional>();

    [InverseProperty("PinvoiceExport")]
    public virtual ICollection<PinvoiceExportDetail> PinvoiceExportDetails { get; } = new List<PinvoiceExportDetail>();

    [ForeignKey("PortOfDischargeId")]
    [InverseProperty("PinvoiceExportPortOfDischarges")]
    public virtual PortInformation? PortOfDischarge { get; set; }

    [ForeignKey("PortOfLoadingId")]
    [InverseProperty("PinvoiceExportPortOfLoadings")]
    public virtual PortInformation? PortOfLoading { get; set; }
}
