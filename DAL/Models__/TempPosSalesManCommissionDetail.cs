using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_POS_sales_man_commission_Details")]
public partial class TempPosSalesManCommissionDetail
{
    [Key]
    [Column("POSSMCDId")]
    public long Possmcdid { get; set; }

    public long? UserId { get; set; }

    [StringLength(500)]
    public string? ReportName { get; set; }

    [StringLength(500)]
    public string? ProductName { get; set; }

    [StringLength(500)]
    public string? BrandName { get; set; }

    [StringLength(500)]
    public string? ModelNo { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BaseYearQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareYearQty { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BaseYearFromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? BaseYearToDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ComperisonYearFromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ComperisonYearToDate { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(50)]
    public string? ContactPerson { get; set; }

    [StringLength(50)]
    public string? AreaName { get; set; }
}
