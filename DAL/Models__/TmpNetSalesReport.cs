using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("tmp_NetSalesReport")]
public partial class TmpNetSalesReport
{
    [Key]
    public long ReportRowId { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(100)]
    public string? Division { get; set; }

    [StringLength(100)]
    public string? Region { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? BuyerName { get; set; }

    [Column(TypeName = "date")]
    public DateTime? Date { get; set; }

    public double? SalesOrderAmount { get; set; }

    public double? SalesReturnAmount { get; set; }

    [StringLength(100)]
    public string? CompanyName { get; set; }

    [Unicode(false)]
    public string? Address { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(100)]
    public string? Param { get; set; }

    public double Net { get; set; }

    public double? SalesQty { get; set; }

    public double? ReturnQty { get; set; }

    public double? NetSatesQty { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LocationName { get; set; }
}
