using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RMAAdjustment")]
[Index("RmaadjustmentId", "Date", Name = "NonClusteredIndex-20150531-135848")]
[Index("BuyerSupplierId", "Date", "Approved", Name = "NonClusteredIndex-20150531-135857")]
public partial class Rmaadjustment
{
    [Key]
    [Column("RMAAdjustmentId")]
    public Guid RmaadjustmentId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long Project { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DliveryReplacedInNo { get; set; }

    /// <summary>
    /// D = Delivery -- Buyer
    /// 
    /// R = Replaced In  -- Supplier
    /// 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string DeliveryReplacedIn { get; set; } = null!;

    public long BuyerSupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public double Amount { get; set; }

    public long CompanyId { get; set; }

    public Guid? VoucherId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedTime { get; set; }

    public long? CancelBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CanceledTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelReason { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("RmaadjustmentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("Rmaadjustments")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CancelBy")]
    [InverseProperty("RmaadjustmentCancelByNavigations")]
    public virtual SecurityUser? CancelByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Rmaadjustments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("RmaadjustmentEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Rmaadjustments")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("Project")]
    [InverseProperty("Rmaadjustments")]
    public virtual Project ProjectNavigation { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("Rmaadjustments")]
    public virtual Voucher? Voucher { get; set; }
}
