using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotation")]
[Index("QuotationNo", Name = "NonClusteredIndex-20150507-120021")]
[Index("QuotationNo", "LocationId", "CompanyId", Name = "NonClusteredIndex-20150507-120035")]
[Index("QuotationNo", "Date", Name = "NonClusteredIndex-20150507-120132")]
public partial class CorpQuotation
{
    [Key]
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

    [StringLength(500)]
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

    [Column(TypeName = "datetime")]
    public DateTime? WorkOrderDate { get; set; }

    [StringLength(5000)]
    [Unicode(false)]
    public string? TemSubject { get; set; }

    [Unicode(false)]
    public string? TemDescription { get; set; }

    [Unicode(false)]
    public string? TemTermsAndCondition { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CorpQuotationApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BankGuranteeBankId")]
    [InverseProperty("CorpQuotations")]
    public virtual Bank? BankGuranteeBank { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CorpQuotations")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("CorpQuotationCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CorpQuotations")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CorpQuotation")]
    public virtual ICollection<CorpQuotationDetail> CorpQuotationDetails { get; } = new List<CorpQuotationDetail>();

    [InverseProperty("CorpQuotation")]
    public virtual ICollection<CorpQuotationTax> CorpQuotationTaxes { get; } = new List<CorpQuotationTax>();

    [ForeignKey("EntryBy")]
    [InverseProperty("CorpQuotationEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CorpQuotations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PaymentModeId")]
    [InverseProperty("CorpQuotations")]
    public virtual PaymentMode? PaymentMode { get; set; }

    [ForeignKey("RequestedBy")]
    [InverseProperty("CorpQuotationRequestedByNavigations")]
    public virtual Employee? RequestedByNavigation { get; set; }

    [InverseProperty("CorpQuotation")]
    public virtual ICollection<SalesOrder> SalesOrders { get; } = new List<SalesOrder>();

    [ForeignKey("SampleProvidedBy")]
    [InverseProperty("CorpQuotationSampleProvidedByNavigations")]
    public virtual SecurityUser? SampleProvidedByNavigation { get; set; }

    [ForeignKey("SampleRequestedBy")]
    [InverseProperty("CorpQuotationSampleRequestedByNavigations")]
    public virtual Employee? SampleRequestedByNavigation { get; set; }
}
