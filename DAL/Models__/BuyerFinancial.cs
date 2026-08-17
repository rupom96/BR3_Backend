using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer_Financial")]
[Index("BuyerFinancialId", "BuyerId", "OpeningDate", "OpeningBalance", Name = "Ind")]
[Index("BuyerId", "OpeningDate", "LedgerLimit", "CreditLimit", "RegularBankId", "AccountType", Name = "Ind1")]
[Index("BuyerId", Name = "NonClusteredIndex-20151005-164042")]
[Index("BuyerId", Name = "UQ__Buyer_Fi__4B81C62B39994AD7", IsUnique = true)]
[Index("BuyerId", "CreditDaysAllowed", "SalesOrderLockGraceDays", Name = "ddrfr")]
public partial class BuyerFinancial
{
    [Key]
    public long BuyerFinancialId { get; set; }

    public long BuyerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    public double OpeningBalance { get; set; }

    [Column("RCOpeningdate", TypeName = "datetime")]
    public DateTime? Rcopeningdate { get; set; }

    [Column("RCOpeningBalance")]
    public double? RcopeningBalance { get; set; }

    public double? LedgerLimit { get; set; }

    public double? CreditLimit { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? CreditDaysAllowed { get; set; }

    public long? PaymentTermsId { get; set; }

    public double? SecurityMoney { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long? RegularBankId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? AccountNumber { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AccountName { get; set; }

    public long? AccountType { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? SalesOrderLockGraceDays { get; set; }

    public double? Settled { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullySettled { get; set; }

    [Column("OverDueYN")]
    [StringLength(1)]
    [Unicode(false)]
    public string? OverDueYn { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SecurityChequeNo { get; set; }

    [Column(TypeName = "date")]
    public DateTime? SecurityChequeExpiryDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? SecurityMoneyDate { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BranchName { get; set; }

    [ForeignKey("AccountType")]
    [InverseProperty("BuyerFinancials")]
    public virtual BankAccountType? AccountTypeNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerFinancial")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerFinancials")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("RegularBankId")]
    [InverseProperty("BuyerFinancials")]
    public virtual Bank? RegularBank { get; set; }
}
