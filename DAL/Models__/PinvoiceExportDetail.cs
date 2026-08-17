using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PInvoiceExportDetail")]
public partial class PinvoiceExportDetail
{
    [Key]
    [Column("PInvoiceExportDetailId")]
    public long PinvoiceExportDetailId { get; set; }

    [Column("PInvoiceExportId")]
    public long PinvoiceExportId { get; set; }

    public long ProductId { get; set; }

    [Column(TypeName = "numeric(18, 2)")]
    public decimal UnitPrice { get; set; }

    public long UnitTypeId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal Quantity { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? BuyerRef { get; set; }

    public Guid? SalesOrderId { get; set; }

    public double? SecondaryPrice { get; set; }

    [InverseProperty("PinvoiceExportDetail")]
    public virtual ICollection<ExportLcdetail> ExportLcdetails { get; } = new List<ExportLcdetail>();

    [ForeignKey("PinvoiceExportId")]
    [InverseProperty("PinvoiceExportDetails")]
    public virtual PinvoiceExport PinvoiceExport { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("PinvoiceExportDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SalesOrderId")]
    [InverseProperty("PinvoiceExportDetails")]
    public virtual SalesOrder? SalesOrder { get; set; }

    [ForeignKey("UnitTypeId")]
    [InverseProperty("PinvoiceExportDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
