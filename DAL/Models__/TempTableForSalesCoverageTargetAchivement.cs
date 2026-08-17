using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempTableForSalesCoverage_TargetAchivement")]
public partial class TempTableForSalesCoverageTargetAchivement
{
    public long? UserId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ReportName { get; set; }

    public long? RegionId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RegionName { get; set; }

    public long? DivisionId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DivisionName { get; set; }

    public long? DistrictId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DistrictName { get; set; }

    public long? AreaId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AreaName { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BuyerCode { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BuyerName { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    public long? CategoryId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ProductCategoryName { get; set; }

    public long? BrandId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BrandName { get; set; }

    public long? GroupId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ProductGroupName { get; set; }

    public double? TargetAmount { get; set; }

    public double? TargetQuantity { get; set; }

    public double? InvoiceQuantity { get; set; }

    public double? InvoiceAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    public string? SerchingGroupNames { get; set; }

    public string? SerchingBrandNames { get; set; }

    public string? SerchingCategoryNames { get; set; }

    public string? SerchingProductNames { get; set; }

    [Key]
    public long RowId { get; set; }
}
