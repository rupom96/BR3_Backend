using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BADStockAdjustment")]
public partial class BadstockAdjustment
{
    [Key]
    [Column("BADStockAdjustmentId")]
    public Guid BadstockAdjustmentId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string AdjustmentNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public bool? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDateTime { get; set; }

    public long? CancelBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public Guid? VoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("BadstockAdjustmentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [InverseProperty("BadstockAdjustment")]
    public virtual ICollection<BadstockAdjustmentDetail> BadstockAdjustmentDetails { get; } = new List<BadstockAdjustmentDetail>();

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("BadstockAdjustments")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CancelBy")]
    [InverseProperty("BadstockAdjustmentCancelByNavigations")]
    public virtual SecurityUser? CancelByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("BadstockAdjustments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BadstockAdjustmentEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("BadstockAdjustments")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("BadstockAdjustments")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("BadstockAdjustments")]
    public virtual Voucher? Voucher { get; set; }
}
