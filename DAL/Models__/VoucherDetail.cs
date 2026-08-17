using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherDetail")]
[Index("VoucherId", "AccountsId", Name = "Ind5")]
[Index("AccountsId", Name = "vcc")]
[Index("VoucherId", "VoucherDetailId", "AccountsId", Name = "vvvv")]
public partial class VoucherDetail
{
    [Key]
    public Guid VoucherDetailId { get; set; }

    public Guid VoucherId { get; set; }

    public long? BiznessEventId { get; set; }

    public long? SubeventId { get; set; }

    public long? BiznessEventTypeId { get; set; }

    [StringLength(5000)]
    [Unicode(false)]
    public string? Particulars { get; set; }

    public long AccountsId { get; set; }

    public double Debit { get; set; }

    public double Credit { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? ProjectId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AccountsAnalysis { get; set; }

    public byte[]? Attachment { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? FilePath { get; set; }

    public int? VoucherDetailOrderBy { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("VoucherDetails")]
    public virtual Account Accounts { get; set; } = null!;

    [InverseProperty("VoucherDetail")]
    public virtual ICollection<AccountsAnalysisTransaction> AccountsAnalysisTransactions { get; } = new List<AccountsAnalysisTransaction>();

    [ForeignKey("BiznessEventId")]
    [InverseProperty("VoucherDetails")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("VoucherDetails")]
    public virtual BiznessEventType? BiznessEventType { get; set; }

    [InverseProperty("VoucherDetail")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [ForeignKey("ProjectId")]
    [InverseProperty("VoucherDetails")]
    public virtual Project? Project { get; set; }

    [ForeignKey("SubeventId")]
    [InverseProperty("VoucherDetails")]
    public virtual BiznessEventDetailSubEvent? Subevent { get; set; }

    [ForeignKey("VoucherId")]
    [InverseProperty("VoucherDetails")]
    public virtual Voucher Voucher { get; set; } = null!;

    [InverseProperty("VoucherDetail")]
    public virtual ICollection<VoucherDetailCheque> VoucherDetailCheques { get; } = new List<VoucherDetailCheque>();
}
