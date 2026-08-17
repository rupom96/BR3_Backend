using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempMarketSalesCoverage")]
public partial class TempMarketSalesCoverage
{
    public long? BuyerId { get; set; }

    public long? UserId { get; set; }

    [StringLength(100)]
    public string? ReportName { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal? TotalSalesAmount { get; set; }

    [Column(TypeName = "date")]
    public DateTime? InvoiceDate { get; set; }

    [StringLength(100)]
    public string? InvoiceNo { get; set; }

    public Guid? SalesOrderId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Key]
    public long RowId { get; set; }
}
