using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Adjustment")]
[Index("BuyerId", "Date", "Approved", Name = "Ind")]
[Index("Date", "SupplierId", "Approved", Name = "Ind1")]
public partial class Adjustment
{
    [Key]
    public long AdjustmentId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string AdjustmentNo { get; set; } = null!;

    public long BiznessEventTypeId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long ProjectId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AdjustmentBuyerSupplier { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string AdjustmentType { get; set; } = null!;

    public long EnteredBy { get; set; }

    public long? BuyerId { get; set; }

    public long? SupplierId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Reason { get; set; }

    public double Amount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public Guid? VoucherId { get; set; }

    public long CompanyId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    public long LocationId { get; set; }

    public double CurrencyRate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public Guid? AdjustmentRequisitionDetailId { get; set; }

    public double? Settled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullySettled { get; set; }

    [Column("OverDueYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? OverDueYn { get; set; }

    public Guid? CollectionId { get; set; }

    public long? ReferenceId { get; set; }

    public long? EmployeeId { get; set; }

    [ForeignKey("AdjustmentRequisitionDetailId")]
    [InverseProperty("Adjustments")]
    public virtual AdjustmentRequisitionDetail? AdjustmentRequisitionDetail { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("AdjustmentApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Adjustments")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("AdjustmentCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CollectionId")]
    [InverseProperty("Adjustments")]
    public virtual Collection? Collection { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Adjustments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("Adjustments")]
    public virtual Employee? Employee { get; set; }

    [InverseProperty("Adjustment")]
    public virtual ICollection<EmployeeGeneratedSalaryPayment> EmployeeGeneratedSalaryPayments { get; } = new List<EmployeeGeneratedSalaryPayment>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("AdjustmentEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("Adjustments")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ReferenceId")]
    [InverseProperty("Adjustments")]
    public virtual AllCompany? Reference { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("Adjustments")]
    public virtual Supplier? Supplier { get; set; }

    [InverseProperty("Adjustment")]
    public virtual ICollection<VattaxAdjustment> VattaxAdjustments { get; } = new List<VattaxAdjustment>();

    [ForeignKey("VoucherId")]
    [InverseProperty("Adjustments")]
    public virtual Voucher? Voucher { get; set; }
}
