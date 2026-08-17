using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_LocationWiseInvoiceSummury")]
public partial class TempLocationWiseInvoiceSummury
{
    [Key]
    [Column("Temp_LocationWiseInvoiceSummuryId")]
    public long TempLocationWiseInvoiceSummuryId { get; set; }

    [StringLength(500)]
    public string? LocationName { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? EmployeeName { get; set; }

    [StringLength(500)]
    public string? ProductGroup { get; set; }

    [StringLength(500)]
    public string? BrandName { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    public double? Quantity { get; set; }

    public double? TotalPrice { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    public double? UnitPrice { get; set; }

    public double? Discount { get; set; }

    [Column("VAT")]
    public double? Vat { get; set; }
}
