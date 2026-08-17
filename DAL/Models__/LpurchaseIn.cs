using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LPurchaseIn")]
[Index("SupplierId", "Date", "Approved", Name = "Ind")]
[Index("LpurhcaseId", "LpurchaseInNo", Name = "NonClusteredIndex-20150531-134852")]
[Index("CompanyId", "LpurchaseInNo", Name = "clcxv")]
[Index("Approved", "CompanyId", "Date", Name = "new11")]
public partial class LpurchaseIn
{
    [Key]
    [Column("LPurhcaseId")]
    public Guid LpurhcaseId { get; set; }

    [Column("LPurchaseInNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string LpurchaseInNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string ReferenceNo { get; set; } = null!;

    public long SupplierId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long EnteredBy { get; set; }

    public long PaymentModeId { get; set; }

    public long PaymentTermsId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public double TotalAmount { get; set; }

    public long CompanyId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PurchaseOrderNo { get; set; }

    public long ProjectId { get; set; }

    public double? PreviousDues { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ChallanNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ChallanDate { get; set; }

    public double CurrencyRate { get; set; }

    public double? AdditionalCost { get; set; }

    public Guid? VoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long BiznessEventTypeId { get; set; }

    [Column("LocationID")]
    public long LocationId { get; set; }

    public double? TotalVat { get; set; }

    [Column("TotalSD")]
    public double? TotalSd { get; set; }

    public double? TotalTax { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? OrderType { get; set; }

    public double? PurchaseDiscount { get; set; }

    [Column("VatPostingByAPI")]
    [StringLength(1)]
    [Unicode(false)]
    public string? VatPostingByApi { get; set; }

    public double? DeductibleAtSource { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("LpurchaseInApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("LpurchaseIns")]
    public virtual BiznessEventType BiznessEventType { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("LpurchaseInCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("LpurchaseIns")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Lpurchase")]
    public virtual ICollection<DebitNote> DebitNotes { get; } = new List<DebitNote>();

    [ForeignKey("EnteredBy")]
    [InverseProperty("LpurchaseInEnteredByNavigations")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [InverseProperty("LpurchaseIn")]
    public virtual ICollection<IndentDetailLpurchaseInDistributor> IndentDetailLpurchaseInDistributors { get; } = new List<IndentDetailLpurchaseInDistributor>();

    [InverseProperty("Lpurchase")]
    public virtual ICollection<LpurchaseInAdditional> LpurchaseInAdditionals { get; } = new List<LpurchaseInAdditional>();

    [InverseProperty("LpurchaseIn")]
    public virtual ICollection<LpurchaseInDetailSerial> LpurchaseInDetailSerials { get; } = new List<LpurchaseInDetailSerial>();

    [InverseProperty("Lpurchase")]
    public virtual ICollection<LpurchaseInDetail> LpurchaseInDetails { get; } = new List<LpurchaseInDetail>();

    [InverseProperty("Lpurchase")]
    public virtual ICollection<PurchaseReturnDetail> PurchaseReturnDetails { get; } = new List<PurchaseReturnDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("LpurchaseIns")]
    public virtual Supplier Supplier { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("LpurchaseIns")]
    public virtual Voucher? Voucher { get; set; }
}
