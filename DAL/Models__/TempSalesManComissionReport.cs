using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_SalesManComissionReport")]
public partial class TempSalesManComissionReport
{
    [StringLength(250)]
    public string? SalesManName { get; set; }

    public long? EmployeeId { get; set; }

    [StringLength(250)]
    public string? TerritoryName { get; set; }

    public long? AreaId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalSalesBase { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalSalesCurrent { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Collection { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Dues { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? OverDues { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Growth { get; set; }

    public long? UserId { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(250)]
    public string? ReportName { get; set; }

    [StringLength(15)]
    public string? ReportType { get; set; }

    [Key]
    public long RowId { get; set; }
}
