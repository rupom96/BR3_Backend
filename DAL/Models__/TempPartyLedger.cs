using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempPartyLedger")]
[Index("Date", Name = "NonClusteredIndex-20150604-112309")]
[Index("UserId", "SortingOrder", Name = "_dta_index_TempPartyLedger_20_1620200822__K29_K30_1_3_4_5_6_7_8_9_10_11_12_13_14_15_16_17_18_19_20_21_23_24_25_26_27_28_31_32")]
[Index("CompanyId", "BuyerId", "Date", "UserId", Name = "aaa")]
public partial class TempPartyLedger
{
    public long? CompanyId { get; set; }

    public long? BuyerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Tag { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double? Debit { get; set; }

    public double? Credit { get; set; }

    public double? TotalSalesAmountCurrentMonth { get; set; }

    public double? TotalSalesAmountLastMonth { get; set; }

    public double? TotalSalesAmountBeforeLastMonth { get; set; }

    public double? TotalPurchaseAmount { get; set; }

    public double? ClearingCheque { get; set; }

    public double? ComingCheque { get; set; }

    public double? DishonoredCheque { get; set; }

    public double? Collected { get; set; }

    public double? LedgerValue { get; set; }

    public double? ChequeInHand { get; set; }

    public double? TotalDue { get; set; }

    public double? CreditLimit { get; set; }

    public double? Balance { get; set; }

    public double? TotalCollectAginstCheque { get; set; }

    [Column("SL")]
    public int? Sl { get; set; }

    public string? BuyerName { get; set; }

    public string? CompanyWithDistributor { get; set; }

    public string? Distributer { get; set; }

    public string? UserName { get; set; }

    public string? FromDate { get; set; }

    public string? ToDate { get; set; }

    public long? UserId { get; set; }

    public long? SortingOrder { get; set; }

    public string? RemarksForQuotationNo { get; set; }

    public string? SalesPersonName { get; set; }

    [Key]
    public Guid RowId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CreditAllowedDays { get; set; }

    public double? DishonoredAdvanceChequeIssue { get; set; }

    public double? AdvanceChequeIssue { get; set; }

    public long? ProjectId { get; set; }
}
