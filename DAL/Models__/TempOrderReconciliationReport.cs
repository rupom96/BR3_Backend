using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_OrderReconciliationReport")]
public partial class TempOrderReconciliationReport
{
    [StringLength(300)]
    public string? BuyerName { get; set; }

    public long? BuyerId { get; set; }

    [StringLength(300)]
    public string? AreaName { get; set; }

    [StringLength(300)]
    public string? IndentNo { get; set; }

    [StringLength(300)]
    public string? SalesOrderNo { get; set; }

    [StringLength(300)]
    public string? InvoiceNo { get; set; }

    public long? NumberOfInvoiceItem { get; set; }

    public long? InvoiceAmount { get; set; }

    [StringLength(300)]
    public string? CarrierName { get; set; }

    [StringLength(300)]
    public string? CarrierRefNo { get; set; }

    public long? UserId { get; set; }

    [StringLength(100)]
    public string? ReportName { get; set; }

    public long? CompanyId { get; set; }

    [Key]
    public long RowId { get; set; }
}
