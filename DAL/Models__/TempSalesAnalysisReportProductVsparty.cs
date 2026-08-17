using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_SalesAnalysisReportProductVSParty")]
public partial class TempSalesAnalysisReportProductVsparty
{
    public long ProductId { get; set; }

    [StringLength(150)]
    public string? ProductName { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ProductSalesQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BonusProductQty { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SalesValue { get; set; }

    public long BuyerId { get; set; }

    [StringLength(150)]
    public string? BuyerName { get; set; }

    public long CompanyId { get; set; }

    public long UserId { get; set; }

    [Key]
    public long RowId { get; set; }
}
