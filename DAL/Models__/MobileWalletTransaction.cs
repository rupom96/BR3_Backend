using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MobileWalletTransaction")]
public partial class MobileWalletTransaction
{
    [Key]
    public long MobileWalletTransactionid { get; set; }

    public long? WalletId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Type { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? EnteredBy { get; set; }

    public long? Locationid { get; set; }

    public long? CompanyId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CommissionAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AppsOrManual { get; set; }

    [Column("MFSNo")]
    [StringLength(35)]
    [Unicode(false)]
    public string Mfsno { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    public long BiznessEventTypeId { get; set; }

    [Column("MFSModeId")]
    public long? MfsmodeId { get; set; }

    public long? ProjectId { get; set; }

    public long? CanceledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelationDate { get; set; }

    [Unicode(false)]
    public string? CancelationReason { get; set; }

    [ForeignKey("CanceledBy")]
    [InverseProperty("MobileWalletTransactionCanceledByNavigations")]
    public virtual SecurityUser? CanceledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileWalletTransactions")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("MobileWalletTransactionEnteredByNavigations")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("Locationid")]
    [InverseProperty("MobileWalletTransactions")]
    public virtual Location? Location { get; set; }

    [ForeignKey("MfsmodeId")]
    [InverseProperty("MobileWalletTransactions")]
    public virtual PaymentMode? Mfsmode { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("MobileWalletTransactions")]
    public virtual Project? Project { get; set; }

    [ForeignKey("WalletId")]
    [InverseProperty("MobileWalletTransactions")]
    public virtual MobileWallet? Wallet { get; set; }
}
