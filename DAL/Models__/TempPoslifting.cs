using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_POSLifting")]
public partial class TempPoslifting
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string ReportName { get; set; } = null!;

    public long? CompanyId { get; set; }

    [Column("UserID")]
    public long UserId { get; set; }

    [StringLength(50)]
    public string? Employeename { get; set; }

    public long? RegionId { get; set; }

    public long? AreaId { get; set; }

    [StringLength(100)]
    public string? AreaName { get; set; }

    public long? MonthLifting { get; set; }

    public long? SalesMonth { get; set; }

    public long? SalesYear { get; set; }

    [Column(TypeName = "date")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ToDate { get; set; }
}
