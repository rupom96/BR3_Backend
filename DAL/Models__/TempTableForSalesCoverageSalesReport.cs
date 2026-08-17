using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempTableForSalesCoverage_SalesReport")]
public partial class TempTableForSalesCoverageSalesReport
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(200)]
    public string? ReportName { get; set; }

    public long? UserId { get; set; }

    public int? RegionId { get; set; }

    [StringLength(50)]
    public string? RegionName { get; set; }

    public int? DivisionId { get; set; }

    [StringLength(50)]
    public string? DivisionName { get; set; }

    public int? DistrictId { get; set; }

    [StringLength(50)]
    public string? DistrictName { get; set; }

    public int? AreaId { get; set; }

    [StringLength(50)]
    public string? AreaName { get; set; }

    public int? BuyerId { get; set; }

    [StringLength(50)]
    public string? BuyerCode { get; set; }

    [StringLength(100)]
    public string? BuyerName { get; set; }

    [StringLength(100)]
    public string? SalesOrderNo { get; set; }

    public int? OrderQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? OrderAmount { get; set; }

    public int? InvoiceQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? InvoiceAmount { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    public string? ProductName { get; set; }

    public long? CategoryId { get; set; }

    [StringLength(100)]
    public string? ProductCategoryName { get; set; }

    public long? BrandId { get; set; }

    [StringLength(100)]
    public string? BrandName { get; set; }

    public long? GroupId { get; set; }

    [StringLength(50)]
    public string? ProductGroupName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PriceAfterDiscount { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? InvoiceDiscount { get; set; }
}
