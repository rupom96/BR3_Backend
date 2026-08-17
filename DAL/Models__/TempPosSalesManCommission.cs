using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("temp_POS_sales_man_commission")]
public partial class TempPosSalesManCommission
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(100)]
    public string ReportName { get; set; } = null!;

    public int? CompanyId { get; set; }

    [Column("UserID")]
    public long UserId { get; set; }

    [StringLength(50)]
    public string? UserName { get; set; }

    [StringLength(50)]
    public string? BuyerId { get; set; }

    [StringLength(50)]
    public string? BuyerName { get; set; }

    [StringLength(50)]
    public string? AreaName { get; set; }

    [StringLength(50)]
    public string? BaseYearFromDate { get; set; }

    [StringLength(50)]
    public string? BaseYearToDate { get; set; }

    [StringLength(50)]
    public string? ComperisonYearFromDate { get; set; }

    [StringLength(50)]
    public string? ComperisonYearToDate { get; set; }

    [StringLength(50)]
    public string? ContactPerson { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ProductLift { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BaseYearQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? BaseYearAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareYearQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CompareYearAmount { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? NoOfInvoice { get; set; }
}
