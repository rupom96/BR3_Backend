using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempTableForStockWithPriceListReport")]
public partial class TempTableForStockWithPriceListReport
{
    [Key]
    public long StockWithPriceListReportModelId { get; set; }

    public long? ProductGroupId { get; set; }

    [StringLength(500)]
    public string? ProductGroupName { get; set; }

    public long? ProductId { get; set; }

    [StringLength(500)]
    public string? ProductName { get; set; }

    public long? PriceTypeId { get; set; }

    [StringLength(50)]
    public string? PriceType { get; set; }

    [StringLength(500)]
    public string? PriceTypeName { get; set; }

    public double? Total { get; set; }

    [StringLength(500)]
    public string? UpperRange { get; set; }

    [StringLength(500)]
    public string? LowerRange { get; set; }

    [StringLength(500)]
    public string? Range { get; set; }

    public double? Price { get; set; }

    public double? ProductPrice { get; set; }

    [StringLength(50)]
    public string? IsDetail { get; set; }

    public double? Quantity { get; set; }

    public double? TotalQuantity { get; set; }

    [StringLength(500)]
    public string? CompanyName { get; set; }

    public string? Addres { get; set; }

    public string? CompanyAdress { get; set; }

    [StringLength(500)]
    public string? UserName { get; set; }

    [StringLength(500)]
    public string? CompanyWithDistributor { get; set; }

    [StringLength(500)]
    public string? Distributer { get; set; }

    public long? UserId { get; set; }

    public long? CompanyId { get; set; }
}
