using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_FinishGoodStockReport")]
public partial class TempFinishGoodStockReport
{
    [StringLength(200)]
    public string? ProductName { get; set; }

    public long? ProductId { get; set; }

    [StringLength(200)]
    public string? BrandName { get; set; }

    [StringLength(200)]
    public string? CompanyName { get; set; }

    public long UserId { get; set; }

    public long? CompanyId { get; set; }

    [Column("CAddress")]
    [StringLength(500)]
    public string? Caddress { get; set; }

    [StringLength(250)]
    public string? Email { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? IndentQtyA { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? IndentQtyUn { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesOrderQtyA { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesOrderQtyUn { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? OpeningQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? StockInQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? StockOutQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ClosingQty { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FromDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Key]
    public long RowId { get; set; }
}
