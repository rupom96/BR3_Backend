using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_AgreementCredit")]
[Index("BuyerId", Name = "NonClusteredIndex-20150505-183658")]
[Index("BuyerId", "BankId", "AccountName", "ChequeNumber", "ChequeAmount", "ChequeDate", Name = "NonClusteredIndex-20150606-155917")]
public partial class BuyerAgreementCredit
{
    [Key]
    public long BuyerAgreementCreditId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AgreementSigned { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ExpiryDate { get; set; }

    [Column("AgreementInterestPSettled", TypeName = "numeric(18, 0)")]
    public decimal? AgreementInterestPsettled { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastRenewed { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? CreditReference { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastCreditReviewed { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NextCreditReview { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long? BankId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AccountName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ChequeNumber { get; set; }

    public double ChequeAmount { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ChequeDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? TradeLiscenceOwnerName { get; set; }

    public double? Agreement { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("BuyerAgreementCredits")]
    public virtual Bank? Bank { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerAgreementCredits")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerAgreementCredits")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
