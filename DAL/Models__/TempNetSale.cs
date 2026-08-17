using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_NetSales")]
public partial class TempNetSale
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string ReportName { get; set; } = null!;

    [StringLength(100)]
    public string? CompanyName { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [Column("UserID")]
    public long UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [Column("EmployeeID")]
    public long? EmployeeId { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(50)]
    public string? BuyerCode { get; set; }

    [StringLength(50)]
    public string? BuyerName { get; set; }

    [StringLength(50)]
    public string? RegionName { get; set; }

    [StringLength(50)]
    public string? DivisionName { get; set; }

    [StringLength(50)]
    public string? DistrictName { get; set; }

    [StringLength(50)]
    public string? AreaName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Discount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesReturnQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesReturnAmount { get; set; }

    [StringLength(100)]
    public string? BarCode { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    public string? ProductName { get; set; }

    [StringLength(50)]
    public string? ProductModel { get; set; }

    [StringLength(50)]
    public string? ProductCategory { get; set; }

    public int? ProductQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ProductPrice { get; set; }

    [StringLength(100)]
    public string? ReturnReason { get; set; }

    [StringLength(20)]
    public string? ReasonSingleOrMulti { get; set; }

    public bool? IsActualOrPercent { get; set; }

    public bool? IsPurchased { get; set; }

    [StringLength(150)]
    public string? InvoiceNo { get; set; }
}
