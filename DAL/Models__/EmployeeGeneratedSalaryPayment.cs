using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee_GeneratedSalaryPayment")]
public partial class EmployeeGeneratedSalaryPayment
{
    [Key]
    public long SalaryPaymentId { get; set; }

    public long? GeneratedSalaryId { get; set; }

    [Column(TypeName = "numeric(18, 4)")]
    public decimal PaidAmount { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public Guid? VoucherId { get; set; }

    public long? AdjustmentId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public long? AccountsId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string PaymentNo { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    [Column("AdvanceYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AdvanceYn { get; set; }

    public long? BuyerId { get; set; }

    [Column("AdjustmentYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? AdjustmentYn { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("EmployeeGeneratedSalaryPayments")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("AdjustmentId")]
    [InverseProperty("EmployeeGeneratedSalaryPayments")]
    public virtual Adjustment? Adjustment { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("EmployeeGeneratedSalaryPaymentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("EmployeeGeneratedSalaryPayments")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("EmployeeGeneratedSalaryPaymentCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("EmployeeGeneratedSalaryPaymentEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("GeneratedSalaryId")]
    [InverseProperty("EmployeeGeneratedSalaryPayments")]
    public virtual EmployeeGeneratedSalary? GeneratedSalary { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("EmployeeGeneratedSalaryPayments")]
    public virtual Voucher? Voucher { get; set; }
}
