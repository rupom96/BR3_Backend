using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Accounts_AnalysisTransaction")]
public partial class AccountsAnalysisTransaction
{
    [Key]
    public Guid AccountAnalysisTransationId { get; set; }

    public Guid VoucherDetailId { get; set; }

    public long AnalysisHeadId { get; set; }

    public double Amount { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Notes { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AnalysisHeadId")]
    [InverseProperty("AccountsAnalysisTransactions")]
    public virtual AccountsAnalysisHead AnalysisHead { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("AccountsAnalysisTransactions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("AccountsAnalysisTransactions")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("AccountsAnalysisTransactions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("VoucherDetailId")]
    [InverseProperty("AccountsAnalysisTransactions")]
    public virtual VoucherDetail VoucherDetail { get; set; } = null!;
}
