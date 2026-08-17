using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Temp_ProductWiseInvoiceSummury")]
public partial class TempProductWiseInvoiceSummury
{
    [Key]
    [Column("Temp_ProductWiseInvoiceSummuryId")]
    public long TempProductWiseInvoiceSummuryId { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? ProductGroupName { get; set; }

    [StringLength(1500)]
    [Unicode(false)]
    public string? ProductName { get; set; }

    [StringLength(500)]
    public string? ModelNo { get; set; }

    public double? UnitPrice { get; set; }

    public double? Quantity { get; set; }

    public long? CompanyId { get; set; }

    public long? UserId { get; set; }

    [StringLength(500)]
    public string? BrandName { get; set; }

    public long? BuyerId { get; set; }

    public double? Discount { get; set; }

    [Column("VAT")]
    public double? Vat { get; set; }
}
