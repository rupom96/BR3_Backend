using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_LocationWiseSalesIncreaseDecreaseReport")]
public partial class TempLocationWiseSalesIncreaseDecreaseReport
{
    [Key]
    [Column("SLID")]
    public long Slid { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(100)]
    public string? ReportName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReportType { get; set; }

    [Column("UserID")]
    public int? UserId { get; set; }

    public int? Id { get; set; }

    [StringLength(50)]
    public string? BasedYear { get; set; }

    [StringLength(50)]
    public string? CompareYear { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BaseYearQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BaseYearAmnt { get; set; }

    [StringLength(50)]
    public string? CompareYearQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareYearAmnt { get; set; }

    [StringLength(50)]
    public string? FromDate { get; set; }

    [StringLength(50)]
    public string? ToDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? MasterRegionId { get; set; }

    public int? RegionId { get; set; }

    public int? ZoneId { get; set; }

    public int? LocationAreaId { get; set; }

    public int? TeritoryId { get; set; }

    public int? CustomerGroupId { get; set; }

    public int? BuyerGradId { get; set; }

    public int? CustomerId { get; set; }

    public int? DivisionId { get; set; }

    public int? DistrictId { get; set; }

    public int? ThanaUpazilaId { get; set; }

    public int? PossitionAreaId { get; set; }

    public int? LandMarkId { get; set; }

    public int? ActualAvg { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? IncreaseOrDecreaseAmt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BaseFromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BaseToDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompareFromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompareToDate { get; set; }
}
