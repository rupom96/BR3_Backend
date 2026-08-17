using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempAccountsLedgerOrActualLedger")]
public partial class TempAccountsLedgerOrActualLedger
{
    [Key]
    public long TempId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? LedgerOrActual { get; set; }

    public long? LocationId { get; set; }

    public long? AccountsId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? VoucherNo { get; set; }

    [Column(TypeName = "ntext")]
    public string? VoucherDescription { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? DebitAmount { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? CreditAmount { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    public double? SecendaryConvRatio { get; set; }

    public double? VoucherCurrencyRate { get; set; }

    [Column("OBInSecondaryCurrency", TypeName = "numeric(18, 2)")]
    public decimal? ObinSecondaryCurrency { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? Balance { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? Balance2 { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? AdjustemntReason { get; set; }

    [Column(TypeName = "ntext")]
    public string? VoucherParticulars { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? BalanceType { get; set; }
}
