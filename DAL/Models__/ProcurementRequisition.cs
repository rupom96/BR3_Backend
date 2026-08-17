using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ProcurementRequisition")]
public partial class ProcurementRequisition
{
    [Key]
    public long ProcurementRequisitionId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string RequisitionNo { get; set; } = null!;

    public long ProjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long RequisitionBy { get; set; }

    public long? EmployeeId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column("CompanyID")]
    public long CompanyId { get; set; }

    [Column("LocationID")]
    public long LocationId { get; set; }

    public long? NextlRequisitionId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long? PaymentModeId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ProcurementRequisitionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("ProcurementRequisitionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProcurementRequisitions")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Requisition")]
    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; } = new List<DeliveryOrderDetail>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("ProcurementRequisitions")]
    public virtual Employee? Employee { get; set; }

    [InverseProperty("NextlRequisition")]
    public virtual ICollection<ProcurementRequisition> InverseNextlRequisition { get; } = new List<ProcurementRequisition>();

    [ForeignKey("LocationId")]
    [InverseProperty("ProcurementRequisitions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("NextlRequisitionId")]
    [InverseProperty("InverseNextlRequisition")]
    public virtual ProcurementRequisition? NextlRequisition { get; set; }

    [InverseProperty("ProcurementRequisition")]
    public virtual ICollection<ProcurementRequisitionDetail> ProcurementRequisitionDetails { get; } = new List<ProcurementRequisitionDetail>();

    [ForeignKey("ProjectId")]
    [InverseProperty("ProcurementRequisitions")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("Requisition")]
    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; } = new List<PurchaseOrderDetail>();

    [ForeignKey("RequisitionBy")]
    [InverseProperty("ProcurementRequisitionRequisitionByNavigations")]
    public virtual SecurityUser RequisitionByNavigation { get; set; } = null!;

    [InverseProperty("Requsition")]
    public virtual ICollection<TransferOrderDetail> TransferOrderDetails { get; } = new List<TransferOrderDetail>();
}
