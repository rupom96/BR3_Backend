using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_POSSalesGrowthReport_Main")]
public partial class TempPossalesGrowthReportMain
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

    public long? BuyerId { get; set; }

    [StringLength(500)]
    public string? BuyerCode { get; set; }

    [StringLength(500)]
    public string? BuyerName { get; set; }

    [StringLength(500)]
    public string? AreaName { get; set; }

    [StringLength(500)]
    public string? DistrictName { get; set; }

    [StringLength(500)]
    public string? DivisionName { get; set; }

    [StringLength(500)]
    public string? RegionName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? IncDecPercent { get; set; }

    public int? Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Amount { get; set; }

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
