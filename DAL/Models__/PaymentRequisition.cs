using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PaymentRequisition")]
public partial class PaymentRequisition
{
    [Key]
    public long PaymentRequisitionId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string PaymentRequisitionNo { get; set; } = null!;

    [Column("PRDate", TypeName = "datetime")]
    public DateTime Prdate { get; set; }

    public long RequestedBy { get; set; }

    public long RequestedDeptTo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Remarks { get; set; } = null!;

    public long SupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDate { get; set; }

    public long? GrandTotal { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PaymentRequisitionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PaymentRequisitionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("PaymentRequisitionEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("PaymentRequisition")]
    public virtual ICollection<PaymentRequisitionDetail> PaymentRequisitionDetails { get; } = new List<PaymentRequisitionDetail>();

    [InverseProperty("PaymentRequisition")]
    public virtual ICollection<Payment> Payments { get; } = new List<Payment>();

    [ForeignKey("RequestedBy")]
    [InverseProperty("PaymentRequisitions")]
    public virtual Employee RequestedByNavigation { get; set; } = null!;

    [ForeignKey("RequestedDeptTo")]
    [InverseProperty("PaymentRequisitions")]
    public virtual Department RequestedDeptToNavigation { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("PaymentRequisitions")]
    public virtual Supplier Supplier { get; set; } = null!;
}
