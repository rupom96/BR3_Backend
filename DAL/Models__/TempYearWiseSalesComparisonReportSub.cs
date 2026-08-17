using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_yearWiseSalesComparisonReport_Sub")]
public partial class TempYearWiseSalesComparisonReportSub
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string ReportName { get; set; } = null!;

    public int? CompanyId { get; set; }

    [Column("UserID")]
    public long UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [StringLength(50)]
    public string? BuyerCode { get; set; }

    [StringLength(50)]
    public string? BuyerName { get; set; }

    [StringLength(50)]
    public string? RegionName { get; set; }

    [StringLength(50)]
    public string? DivisionName { get; set; }

    [StringLength(50)]
    public string? DistrictName { get; set; }

    [StringLength(50)]
    public string? AreaName { get; set; }

    [StringLength(50)]
    public string? FromDate { get; set; }

    [StringLength(50)]
    public string? ToDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompairToQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompairToAmnt { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompairWithQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompairWithAmnt { get; set; }

    [StringLength(50)]
    public string? FiscalYear { get; set; }

    public bool? IsActualOrPercent { get; set; }
}
