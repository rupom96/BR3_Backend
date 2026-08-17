using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Collection")]
[Index("BuyerId", "Date", "Approved", Name = "Ind1")]
[Index("LocationId", "Approved", "CollectionId", "CollectionModeId", "BuyerId", Name = "_dta_index_Collection_20_1489440380__K22_K10_K1_K8_K4_6")]
[Index("Date", "LocationId", "Approved", "CompanyId", Name = "_dta_index_Collection_20_1489440380__K22_K6_K10_K21_1_2_3_4_5_8_9_18")]
[Index("BuyerId", "CompanyId", Name = "bsg")]
[Index("CollectionNo", Name = "dd", AllDescending = true)]
public partial class Collection
{
    [Key]
    public Guid CollectionId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string CollectionNo { get; set; } = null!;

    public long? CollectedBy { get; set; }

    public long BuyerId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string CollectionAgainst { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long CollectionTypeId { get; set; }

    public long CollectionModeId { get; set; }

    public double CollectedAmount { get; set; }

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

    public long? ProjectId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public Guid? VoucherId { get; set; }

    public double CurrencyRate { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? InvoiceNo { get; set; }

    public long? EntryBy { get; set; }

    public long? IndentDistributorId { get; set; }

    public long? PaymentId { get; set; }

    public long? DepositedBankId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNo { get; set; }

    [Column("MRNumber")]
    [StringLength(30)]
    public string? Mrnumber { get; set; }

    [StringLength(30)]
    public string? AuthorizationNumber { get; set; }

    public double? Settled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullySettled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AgainstMultiBuyer { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TransactionId { get; set; }

    public double? PreviousOutstanding { get; set; }

    public long? ServiceCallId { get; set; }

    [InverseProperty("Collection")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CollectionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Collections")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("CollectionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [InverseProperty("Collection")]
    public virtual ICollection<ChequeAwb> ChequeAwbs { get; } = new List<ChequeAwb>();

    [InverseProperty("Collection")]
    public virtual ICollection<ChequeDetail> ChequeDetails { get; } = new List<ChequeDetail>();

    [InverseProperty("Collection")]
    public virtual ICollection<ChequeHistory> ChequeHistories { get; } = new List<ChequeHistory>();

    [ForeignKey("CollectedBy")]
    [InverseProperty("Collections")]
    public virtual Employee? CollectedByNavigation { get; set; }

    [InverseProperty("Collection")]
    public virtual ICollection<CollectionBuyer> CollectionBuyers { get; } = new List<CollectionBuyer>();

    [InverseProperty("Collection")]
    public virtual ICollection<CollectionHire> CollectionHires { get; } = new List<CollectionHire>();

    [InverseProperty("Collection")]
    public virtual ICollection<CollectionIndent> CollectionIndents { get; } = new List<CollectionIndent>();

    [InverseProperty("Collection")]
    public virtual ICollection<CollectionInvoice> CollectionInvoices { get; } = new List<CollectionInvoice>();

    [ForeignKey("CollectionModeId")]
    [InverseProperty("Collections")]
    public virtual PaymentMode CollectionMode { get; set; } = null!;

    [InverseProperty("Collection")]
    public virtual ICollection<CollectionTax> CollectionTaxes { get; } = new List<CollectionTax>();

    [ForeignKey("CollectionTypeId")]
    [InverseProperty("Collections")]
    public virtual BiznessEventType CollectionType { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("Collections")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DepositedBankId")]
    [InverseProperty("Collections")]
    public virtual Bank? DepositedBank { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("CollectionEntryByNavigations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("Collections")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("Collections")]
    public virtual Project? Project { get; set; }

    [InverseProperty("Collection")]
    public virtual ICollection<SalesDetailCollection> SalesDetailCollections { get; } = new List<SalesDetailCollection>();

    [ForeignKey("ServiceCallId")]
    [InverseProperty("Collections")]
    public virtual ServiceCall? ServiceCall { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("Collections")]
    public virtual Voucher? Voucher { get; set; }
}
