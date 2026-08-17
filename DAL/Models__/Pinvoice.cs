using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PInvoice")]
[Index("PinvoiceNo", Name = "NonClusteredIndex-20150505-104628")]
[Index("Date", "Approved", Name = "NonClusteredIndex-20150505-104638")]
[Index("PinvoiceNo", Name = "NonClusteredIndex-20150811-155425", IsUnique = true)]
public partial class Pinvoice
{
    [Key]
    [Column("PInvoiceId")]
    public long PinvoiceId { get; set; }

    [Column("PInvoiceNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string PinvoiceNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long SupplierId { get; set; }

    [Column("LCSupplierId")]
    public long? LcsupplierId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ShipmentMode { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string PriceStyle { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public double? Ammendment { get; set; }

    [Column("OriginalPInvoiceId")]
    public long? OriginalPinvoiceId { get; set; }

    public long? PurchaseOrderId { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PinCancelled { get; set; }

    [Unicode(false)]
    public string? TermsAndCondition { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? IndentNo { get; set; }

    public Guid? SalesOrderId { get; set; }

    public double? Duty { get; set; }

    [Column("CNFCharge")]
    public double? Cnfcharge { get; set; }

    [Column("PIAttachedFile")]
    public byte[]? PiattachedFile { get; set; }

    public long BiznessEventTypeId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PinvoiceApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PinvoiceCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Pinvoices")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Pinvoice")]
    public virtual ICollection<CostSheet> CostSheets { get; } = new List<CostSheet>();

    [InverseProperty("OriginalPinvoice")]
    public virtual ICollection<Pinvoice> InverseOriginalPinvoice { get; } = new List<Pinvoice>();

    [ForeignKey("LcsupplierId")]
    [InverseProperty("PinvoiceLcsuppliers")]
    public virtual Supplier? Lcsupplier { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("Pinvoices")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("OriginalPinvoiceId")]
    [InverseProperty("InverseOriginalPinvoice")]
    public virtual Pinvoice? OriginalPinvoice { get; set; }

    [InverseProperty("Pinvoice")]
    public virtual ICollection<PinvoiceDetail> PinvoiceDetails { get; } = new List<PinvoiceDetail>();

    [ForeignKey("PurchaseOrderId")]
    [InverseProperty("Pinvoices")]
    public virtual PurchaseOrder? PurchaseOrder { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("Pinvoices")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("PinvoiceSuppliers")]
    public virtual Supplier Supplier { get; set; } = null!;
}
