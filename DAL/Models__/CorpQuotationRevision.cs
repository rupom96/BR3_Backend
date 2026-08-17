using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotation_Revision")]
public partial class CorpQuotationRevision
{
    [Key]
    public long CorporateQuotationRevisionId { get; set; }

    public long CorpQuotationId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string QuotationNo { get; set; } = null!;

    public double RevisionNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long? RequestedBy { get; set; }

    public long EntryBy { get; set; }

    public long BuyerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? Salutation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Note { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? TermsAndCondition { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PlaceOfDelivery { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReportSubject { get; set; }

    public long? PaymentModeId { get; set; }

    public double? ServiceCharge { get; set; }

    public double? TotalAmount { get; set; }

    public double? Commission { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CommissionPerson { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public bool? WorkOrder { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? WorkOrderNo { get; set; }

    public bool? BankGurantee { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BankGuranteeNo { get; set; }

    public long? BankGuranteeBankId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BankGuranteeExpiryDate { get; set; }

    public double? GurenteeAmount { get; set; }

    public bool? Sample { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SampleProvidingDate { get; set; }

    public long? SampleProvidedBy { get; set; }

    public long? SampleRequestedBy { get; set; }

    public double? EarnestMoneyP { get; set; }

    public double? EarnestMoney { get; set; }

    public double? SecurityDepositP { get; set; }

    public double? SecurityDeposit { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public double? MarginAmount { get; set; }

    public double? BankExpAmount { get; set; }

    public bool? SalesComplete { get; set; }

    [Column("PONo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Pono { get; set; }

    [Column("PODate", TypeName = "datetime")]
    public DateTime? Podate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CorpQuotationRevisionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BankGuranteeBankId")]
    [InverseProperty("CorpQuotationRevisions")]
    public virtual Bank? BankGuranteeBank { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CorpQuotationRevisions")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("CorpQuotationRevisionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CorpQuotationRevisions")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CorpQuotationRevision")]
    public virtual ICollection<CorpQuotationTaxRevision> CorpQuotationTaxRevisions { get; } = new List<CorpQuotationTaxRevision>();

    [ForeignKey("EntryBy")]
    [InverseProperty("CorpQuotationRevisionEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CorpQuotationRevisions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PaymentModeId")]
    [InverseProperty("CorpQuotationRevisions")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [ForeignKey("RequestedBy")]
    [InverseProperty("CorpQuotationRevisionRequestedByNavigations")]
    public virtual Employee? RequestedByNavigation { get; set; }

    [ForeignKey("SampleProvidedBy")]
    [InverseProperty("CorpQuotationRevisionSampleProvidedByNavigations")]
    public virtual SecurityUser? SampleProvidedByNavigation { get; set; }

    [ForeignKey("SampleRequestedBy")]
    [InverseProperty("CorpQuotationRevisionSampleRequestedByNavigations")]
    public virtual Employee? SampleRequestedByNavigation { get; set; }
}
