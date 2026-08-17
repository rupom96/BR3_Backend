using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_LimStockReport")]
public partial class TempLimStockReport
{
    [Key]
    [Column("Temp_LimStId")]
    public long TempLimStId { get; set; }

    [Column("SDate", TypeName = "datetime")]
    public DateTime? Sdate { get; set; }

    [StringLength(250)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Qty { get; set; }

    [StringLength(10)]
    public string? LimStatus { get; set; }

    public long CompanyId { get; set; }

    public long? UserId { get; set; }

    public long? ProductId { get; set; }

    [StringLength(150)]
    public string? StatusNo { get; set; }

    [StringLength(50)]
    public string? ReportType { get; set; }
}
