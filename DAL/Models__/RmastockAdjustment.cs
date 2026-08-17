using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMAStockAdjustment")]
public partial class RmastockAdjustment
{
    [Key]
    [Column("RMAStockAdjustmentId")]
    public Guid RmastockAdjustmentId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long ProjectId { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string AdjustmentNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public Guid? VoucherId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedTime { get; set; }

    public long? CanceledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CanceledTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("RmastockAdjustmentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("RmastockAdjustments")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CanceledBy")]
    [InverseProperty("RmastockAdjustmentCanceledByNavigations")]
    public virtual SecurityUser? CanceledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("RmastockAdjustments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("RmastockAdjustmentEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("RmastockAdjustments")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("RmastockAdjustments")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("RmastockAdjustment")]
    public virtual ICollection<RmastockAdjustmentDetail> RmastockAdjustmentDetails { get; } = new List<RmastockAdjustmentDetail>();

    [ForeignKey("VoucherId")]
    [InverseProperty("RmastockAdjustments")]
    public virtual Voucher? Voucher { get; set; }
}
