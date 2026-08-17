using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_SalesPersonWiseCustomerPurchaseReport_Main")]
public partial class TempSalesPersonWiseCustomerPurchaseReportMain
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string ReportName { get; set; } = null!;

    [StringLength(100)]
    public string? CompanyName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    [Column("UserID")]
    public long UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    public long? EmployeeId { get; set; }

    [StringLength(50)]
    public string? EmployeeName { get; set; }

    [StringLength(50)]
    public string? Designation { get; set; }

    [StringLength(50)]
    public string? TerritoryName { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(50)]
    public string? BuyerCode { get; set; }

    [StringLength(100)]
    public string? BuyerName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PosPercent { get; set; }

    [StringLength(100)]
    public string? ReturnReason { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ReturnQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ReturnAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? MonthlyTargetAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? MonthlyAchivedAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? YearlyTargetAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? YearlyAchivedAmount { get; set; }

    [StringLength(20)]
    public string? ReasonSingleOrMulti { get; set; }

    public bool? IsPurchased { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NoOfInvoice { get; set; }

    public double? TotalInvoiceAmount { get; set; }
}
