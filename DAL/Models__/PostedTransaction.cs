using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PostedTransaction")]
[Index("VoucherId", "Date", "AccountsId", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150529-122156")]
[Index("AccountsId", "Date", Name = "NonClusteredIndex-20150704-111416")]
[Index("VoucherId", "AccountsId", Name = "VACID")]
public partial class PostedTransaction
{
    [Key]
    public long PostedTransactionId { get; set; }

    public Guid VoucherId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long AccountsId { get; set; }

    public double Amount { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string BalanceType { get; set; } = null!;

    public long? BiznessEventId { get; set; }

    public long? SubeventId { get; set; }

    public long? BiznessEventTypeId { get; set; }

    public long CompanyId { get; set; }

    public double CurrencyRate { get; set; }

    public long LocationId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public Guid? VoucherDetailId { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("PostedTransactions")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("BiznessEventId")]
    [InverseProperty("PostedTransactions")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("PostedTransactions")]
    public virtual BiznessEventType? BiznessEventType { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("PostedTransactions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("PostedTransactions")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("PostedTransactions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("SubeventId")]
    [InverseProperty("PostedTransactions")]
    public virtual BiznessEventDetailSubEvent? Subevent { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("PostedTransactions")]
    public virtual Voucher Voucher { get; set; } = null!;

    [ForeignKey("VoucherDetailId")]
    [InverseProperty("PostedTransactions")]
    public virtual VoucherDetail? VoucherDetail { get; set; }
}
