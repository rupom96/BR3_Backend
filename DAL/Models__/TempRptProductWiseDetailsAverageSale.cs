using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_rpt_ProductWiseDetailsAverageSales")]
public partial class TempRptProductWiseDetailsAverageSale
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ReportName { get; set; } = null!;

    public long UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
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

    [StringLength(50)]
    [Unicode(false)]
    public string? CategoryName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ModelName { get; set; }

    public double? Average { get; set; }
}
