using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_POSSalesGrowthReport_Sub")]
public partial class TempPossalesGrowthReportSub
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string ReportName { get; set; } = null!;

    [Column("UserID")]
    public long UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [StringLength(500)]
    public string? CompanyName { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [Column("CompareTo_FromDate", TypeName = "datetime")]
    public DateTime? CompareToFromDate { get; set; }

    [Column("CompareTo_ToDate", TypeName = "datetime")]
    public DateTime? CompareToToDate { get; set; }

    [Column("CompareWith_FromDate", TypeName = "datetime")]
    public DateTime? CompareWithFromDate { get; set; }

    [Column("CompareWith_ToDate", TypeName = "datetime")]
    public DateTime? CompareWithToDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(500)]
    public string? BuyerCode { get; set; }

    [StringLength(500)]
    public string? BuyerName { get; set; }

    [StringLength(500)]
    public string? ProductGroup { get; set; }

    [StringLength(500)]
    public string? ProductCategory { get; set; }

    [StringLength(500)]
    public string? ProductBrand { get; set; }

    [StringLength(500)]
    public string? ProductModel { get; set; }

    [StringLength(500)]
    public string? ProductName { get; set; }

    public int? NoOfQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalAmount { get; set; }

    [StringLength(20)]
    public string? IncOrDec { get; set; }

    [StringLength(20)]
    public string? ActOrPerc { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareToQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareToAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareWithQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareWithAmount { get; set; }
}
