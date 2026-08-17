using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TempCreditList")]
public partial class TempCreditList
{
    public long? BuyerId { get; set; }

    public long? SalesPersonId { get; set; }

    [Unicode(false)]
    public string? SalesPersonName { get; set; }

    [Unicode(false)]
    public string? DealerName { get; set; }

    public double? CheckBounceAmount { get; set; }

    public double? ActualAmount { get; set; }

    public double? NetAmount { get; set; }

    public double? NetOutstandingAmount { get; set; }

    public double? CreditLimit { get; set; }

    public double? AllowedDays { get; set; }

    public double? CreditEnjoyed { get; set; }

    public double? LastPayment { get; set; }

    public long? UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FromDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ToDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserName { get; set; }

    public double? CheckInHand { get; set; }

    [Key]
    public long RowId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? BuyerCode { get; set; }

    public double? SecurityMoney { get; set; }

    [Column("RPT_ReportOpenDate", TypeName = "datetime")]
    public DateTime? RptReportOpenDate { get; set; }

    [Column("RPT_UniqueCode")]
    [StringLength(20)]
    [Unicode(false)]
    public string? RptUniqueCode { get; set; }

    public long? CompanyId { get; set; }

    public long? DepartmentId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DepartmentName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastCollectionDate { get; set; }

    public double? LastCollectedAmount { get; set; }
}
