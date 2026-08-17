using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseOrderDetail_Tax")]
public partial class PurchaseOrderDetailTax
{
    [Key]
    [Column("PurchaseOrderDetail_TaxId")]
    public long PurchaseOrderDetailTaxId { get; set; }

    public long? PurchaseOrderDetailId { get; set; }

    public long? TaxId { get; set; }

    public double? TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? TaxOn { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? IsIncluded { get; set; }

    [ForeignKey("PurchaseOrderDetailId")]
    [InverseProperty("PurchaseOrderDetailTaxes")]
    public virtual PurchaseOrderDetail? PurchaseOrderDetail { get; set; }

    [ForeignKey("TaxId")]
    [InverseProperty("PurchaseOrderDetailTaxes")]
    public virtual Tax? Tax { get; set; }
}
