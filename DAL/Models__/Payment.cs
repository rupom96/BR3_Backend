using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Payment")]
[Index("SupplierId", "Date", "Approved", Name = "Ind")]
public partial class Payment
{
    [Key]
    public long PaymentId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string PaymentNo { get; set; } = null!;

    public long? PaymentBy { get; set; }

    public long SupplierId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? PaymentAgainst { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long PaymentTypeId { get; set; }

    public long? PaymentModeId { get; set; }

    public double PaidAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancellationReason { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [Column("AgainstRCheque")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AgainstRcheque { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RchequeNo { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public Guid? VoucherId { get; set; }

    public long? ProjectId { get; set; }

    public double CurrencyRate { get; set; }

    public long? IndentDistributorid { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PaymentReceived { get; set; }

    public long? DepositedBankId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [Column("MRNumber")]
    [StringLength(30)]
    public string? Mrnumber { get; set; }

    [StringLength(30)]
    public string? AuthorizationNumber { get; set; }

    public long EntryBy { get; set; }

    public long? PaymentRequisitionId { get; set; }

    public long? ServiceCallId { get; set; }

    public Guid? SalesOrderId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("PaymentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("PaymentCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [InverseProperty("Payment")]
    public virtual ICollection<ChequeAwbpayment> ChequeAwbpayments { get; } = new List<ChequeAwbpayment>();

    [InverseProperty("Payment")]
    public virtual ICollection<ChequeDetailPayment> ChequeDetailPayments { get; } = new List<ChequeDetailPayment>();

    [InverseProperty("Paymeny")]
    public virtual ICollection<ChequeHistory> ChequeHistories { get; } = new List<ChequeHistory>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Payments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DepositedBankId")]
    [InverseProperty("Payments")]
    public virtual Bank? DepositedBank { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("Payments")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Payment")]
    public virtual ICollection<PaymentAttachment> PaymentAttachments { get; } = new List<PaymentAttachment>();

    [ForeignKey("PaymentBy")]
    [InverseProperty("Payments")]
    public virtual Employee? PaymentByNavigation { get; set; }

    [InverseProperty("Payment")]
    public virtual ICollection<PaymentIndent> PaymentIndents { get; } = new List<PaymentIndent>();

    [ForeignKey("PaymentRequisitionId")]
    [InverseProperty("Payments")]
    public virtual PaymentRequisition? PaymentRequisition { get; set; }

    [InverseProperty("Payment")]
    public virtual ICollection<PaymentTax> PaymentTaxes { get; } = new List<PaymentTax>();

    [ForeignKey("ProjectId")]
    [InverseProperty("Payments")]
    public virtual Project? Project { get; set; }

    [ForeignKey("SalesOrderId")]
    [InverseProperty("Payments")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("ServiceCallId")]
    [InverseProperty("Payments")]
    public virtual ServiceCall? ServiceCall { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("Payments")]
    public virtual Supplier Supplier { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("Payments")]
    public virtual Voucher? Voucher { get; set; }
}
