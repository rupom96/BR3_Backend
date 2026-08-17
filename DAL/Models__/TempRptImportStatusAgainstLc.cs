using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_rpt_ImportStatusAgainstLC")]
public partial class TempRptImportStatusAgainstLc
{
    [Key]
    public long Id { get; set; }

    [StringLength(100)]
    public string? ReportName { get; set; }

    public long? UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [StringLength(100)]
    public string? CompanyName { get; set; }

    [StringLength(200)]
    public string? CompanyAddress { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    [Column("LCNo")]
    [StringLength(50)]
    public string? Lcno { get; set; }

    [Column("LCDate", TypeName = "datetime")]
    public DateTime? Lcdate { get; set; }

    [Column("LCQuantity")]
    public int? Lcquantity { get; set; }

    public int? ImportQuantity { get; set; }

    public int? RestQuantity { get; set; }

    public long? CompanyId { get; set; }

    public double? Cost { get; set; }
}
