using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_MyLocationAndSalesmanWiseTargetVsAchievement")]
public partial class TempMyLocationAndSalesmanWiseTargetVsAchievement
{
    public long? UserId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ReportName { get; set; }

    public long? ReportType { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ReportTypeName { get; set; }

    public long? Id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Name { get; set; }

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

    public long? MonthList { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Key]
    public long RowId { get; set; }
}
