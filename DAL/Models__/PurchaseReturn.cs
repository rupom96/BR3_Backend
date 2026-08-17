using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseReturn")]
[Index("SupplierId", "Date", "Approved", Name = "Ind")]
public partial class PurchaseReturn
{
    [Key]
    public long PurchaseReturnId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string PurchaseReturnNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long SupplierId { get; set; }

    public double Total { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public Guid? VoucherId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long ProjectId { get; set; }

    public double CurrencyRate { get; set; }

    public long BiznessEventTypeId { get; set; }

    public double? Deduction { get; set; }

    [Column("DeductionVM")]
    public double? DeductionVm { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PurchaseReturnApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("PurchaseReturns")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("PurchaseReturnCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PurchaseReturns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("PurchaseReturns")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("PurchaseReturns")]
    public virtual Project Project { get; set; } = null!;

    [InverseProperty("PurchaseReturn")]
    public virtual ICollection<PurchaseReturnDetailSerial> PurchaseReturnDetailSerials { get; } = new List<PurchaseReturnDetailSerial>();

    [InverseProperty("PurchaseReturn")]
    public virtual ICollection<PurchaseReturnDetail> PurchaseReturnDetails { get; } = new List<PurchaseReturnDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("PurchaseReturns")]
    public virtual Supplier Supplier { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("PurchaseReturnUsers")]
    public virtual SecurityUser User { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("PurchaseReturns")]
    public virtual Voucher? Voucher { get; set; }
}
