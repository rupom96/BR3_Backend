using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_DistributionHierarchyWiseAndProductWiseOrderAnalysisReport")]
public partial class TempDistributionHierarchyWiseAndProductWiseOrderAnalysisReport
{
    [Key]
    public long ReportId { get; set; }

    [Column("Product Group/Brand/Category")]
    [StringLength(100)]
    public string? ProductGroupBrandCategory { get; set; }

    [StringLength(100)]
    public string? NoOfOrderCollected { get; set; }

    [StringLength(100)]
    public string? NoOfBuyer { get; set; }

    [StringLength(100)]
    public string? AvgNumberOfOrder { get; set; }

    [StringLength(100)]
    public string? TotalValueOfOrder { get; set; }

    [StringLength(100)]
    public string? AvgValueOfOrder { get; set; }

    [StringLength(100)]
    public string? NoOfSalesPerson { get; set; }

    [StringLength(100)]
    public string? SalesPersonWiseAvgValue { get; set; }

    public long? UserId { get; set; }

    public long? CompanyId { get; set; }
}
