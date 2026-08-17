using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AdjustmentRequisition")]
[Index("Date", "Approved", Name = "Ind")]
public partial class AdjustmentRequisition
{
    [Key]
    public Guid AdjustmentRequisitionId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string AdjustmentRequisitionNo { get; set; } = null!;

    public long? ProjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    public long? BuyerId { get; set; }

    public long? SupplierId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public double? TotalAmount { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long? AdjustmentRequisitionFrom { get; set; }

    public long? AdjustmentRequisitionTo { get; set; }

    public long? BiznessEventTypeId { get; set; }

    [InverseProperty("AdjustmentRequisition")]
    public virtual ICollection<AdjustmentRequisitionDetail> AdjustmentRequisitionDetails { get; } = new List<AdjustmentRequisitionDetail>();

    [ForeignKey("AdjustmentRequisitionFrom")]
    [InverseProperty("AdjustmentRequisitionAdjustmentRequisitionFromNavigations")]
    public virtual Company? AdjustmentRequisitionFromNavigation { get; set; }

    [ForeignKey("AdjustmentRequisitionTo")]
    [InverseProperty("AdjustmentRequisitionAdjustmentRequisitionToNavigations")]
    public virtual Company? AdjustmentRequisitionToNavigation { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("AdjustmentRequisitionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("AdjustmentRequisitions")]
    public virtual BiznessEventType? BiznessEventType { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("AdjustmentRequisitions")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("AdjustmentRequisitionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("AdjustmentRequisitionCompanies")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("AdjustmentRequisitionEntryByNavigations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("AdjustmentRequisitions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("AdjustmentRequisitions")]
    public virtual Project? Project { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("AdjustmentRequisitions")]
    public virtual Supplier? Supplier { get; set; }
}
