using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CSSheetDetail")]
public partial class CssheetDetail
{
    [Key]
    [Column("CSSheetDetailId")]
    public long CssheetDetailId { get; set; }

    [Column("CSId")]
    public long Csid { get; set; }

    public long SupplierId { get; set; }

    public long? ProductId { get; set; }

    public double? ProductUnitPrice { get; set; }

    public double? ProductQty { get; set; }

    public double? TotalAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? WarantyYears { get; set; }

    [Column("VAT")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Vat { get; set; }

    [Column("VATAmount")]
    public double? Vatamount { get; set; }

    [Column("AIT")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Ait { get; set; }

    [Column("AITAmount")]
    public double? Aitamount { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? StockAvailability { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PaymentMethod { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? PaymentTerms { get; set; }

    public short? CreditDays { get; set; }

    public short? DeliveryLeadTime { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Comments { get; set; }

    public short? PrefferedPosition { get; set; }

    [StringLength(800)]
    [Unicode(false)]
    public string? RequisitionNo { get; set; }

    public byte[]? AttachedFile { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? FilePath { get; set; }

    [ForeignKey("Csid")]
    [InverseProperty("CssheetDetails")]
    public virtual Cssheet Cs { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CssheetDetails")]
    public virtual Product? Product { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("CssheetDetails")]
    public virtual Supplier Supplier { get; set; } = null!;
}
