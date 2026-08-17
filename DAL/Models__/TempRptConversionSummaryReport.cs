using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_rpt_ConversionSummaryReport")]
public partial class TempRptConversionSummaryReport
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string? ReportName { get; set; }

    [Column("UserID")]
    public long? UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CompanyName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CompanyAddress { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ConversionDate { get; set; }

    public long? ConversionId { get; set; }

    [StringLength(100)]
    public string? ConversionNo { get; set; }

    [StringLength(100)]
    public string? PreparedBy { get; set; }

    [StringLength(50)]
    public string? BatchNo { get; set; }

    [StringLength(100)]
    public string? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    [StringLength(50)]
    public string? GroupHeader { get; set; }

    [StringLength(100)]
    public string? ConversionSerial { get; set; }

    [StringLength(100)]
    public string? ConversionProduct { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ConversionQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ConversionCost { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? UnitCost { get; set; }
}
