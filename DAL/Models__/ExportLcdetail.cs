using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ExportLCDetail")]
public partial class ExportLcdetail
{
    [Key]
    [Column("ExportLCDetailId")]
    public long ExportLcdetailId { get; set; }

    [Column("ExportLCId")]
    public long ExportLcid { get; set; }

    [Column("PInvoiceExportDetailId")]
    public long PinvoiceExportDetailId { get; set; }

    public long ProductId { get; set; }

    public long UnitTypeId { get; set; }

    public double Quantity { get; set; }

    public double Price { get; set; }

    public double SecondaryPrice { get; set; }

    public double ExchangeRate { get; set; }

    [ForeignKey("ExportLcid")]
    [InverseProperty("ExportLcdetails")]
    public virtual ExportLc ExportLc { get; set; } = null!;

    [ForeignKey("PinvoiceExportDetailId")]
    [InverseProperty("ExportLcdetails")]
    public virtual PinvoiceExportDetail PinvoiceExportDetail { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ExportLcdetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("ExportLcdetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
