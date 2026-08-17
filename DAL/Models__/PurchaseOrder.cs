using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseOrder")]
public partial class PurchaseOrder
{
    [Key]
    public long PurchaseOrderId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string PurchaseOrderNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? OrderRefNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Column("POEnteredBy")]
    public long PoenteredBy { get; set; }

    public long? EmployeeId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double TotalAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpectedShipmentDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ExpectedPaymentReleaseDate { get; set; }

    public long SupplierId { get; set; }

    [Column("LCSupplierId")]
    public long? LcsupplierId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? ShipmentMode { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? PriceStyle { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    /// <summary>
    /// delivery to location
    /// </summary>
    public long? DeliveryTo { get; set; }

    public long? PaymentModeId { get; set; }

    public double? AdditionalCost { get; set; }

    public long? PortOfLoadingId { get; set; }

    public long? PortOfDischargeId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string PurchaseOrderType { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? PartialShipment { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string ShipTo { get; set; } = null!;

    [Column("PSI")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Psi { get; set; }

    [Unicode(false)]
    public string TermsAndCondition { get; set; } = null!;

    [Unicode(false)]
    public string? PaymentTerms { get; set; }

    [Column("OriginalDONumber")]
    [StringLength(50)]
    [Unicode(false)]
    public string? OriginalDonumber { get; set; }

    public Guid? SalesOrderId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? OrderType { get; set; }

    public double? TotalVat { get; set; }

    public double? TotalTax { get; set; }

    [Column("TotalSD")]
    public double? TotalSd { get; set; }

    public double? Discount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? DiscountType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ContactNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeliveryDate { get; set; }

    public bool? Ordered { get; set; }

    public long? OrderedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OrderedTime { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PurchaseOrderApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PurchaseOrderCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PurchaseOrders")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DeliveryTo")]
    [InverseProperty("PurchaseOrderDeliveryToNavigations")]
    public virtual Location? DeliveryToNavigation { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("PurchaseOrders")]
    public virtual Employee? Employee { get; set; }

    [ForeignKey("LcsupplierId")]
    [InverseProperty("PurchaseOrderLcsuppliers")]
    public virtual Supplier? Lcsupplier { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("PurchaseOrderLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("OrderedBy")]
    [InverseProperty("PurchaseOrderOrderedByNavigations")]
    public virtual SecurityUser? OrderedByNavigation { get; set; }

    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<Pinvoice> Pinvoices { get; } = new List<Pinvoice>();

    [ForeignKey("PoenteredBy")]
    [InverseProperty("PurchaseOrderPoenteredByNavigations")]
    public virtual SecurityUser PoenteredByNavigation { get; set; } = null!;

    [ForeignKey("PortOfDischargeId")]
    [InverseProperty("PurchaseOrderPortOfDischarges")]
    public virtual PortInformation? PortOfDischarge { get; set; }

    [ForeignKey("PortOfLoadingId")]
    [InverseProperty("PurchaseOrderPortOfLoadings")]
    public virtual PortInformation? PortOfLoading { get; set; }

    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<PreImportIn> PreImportIns { get; } = new List<PreImportIn>();

    [InverseProperty("PurchaseOrder")]
    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; } = new List<PurchaseOrderDetail>();

    [ForeignKey("SalesOrderId")]
    [InverseProperty("PurchaseOrders")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("PurchaseOrderSuppliers")]
    public virtual Supplier Supplier { get; set; } = null!;
}
