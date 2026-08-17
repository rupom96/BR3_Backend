using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PurchaseReturnDetail_Tax")]
public partial class PurchaseReturnDetailTax
{
    [Key]
    [Column("PurchaseReturnDetail_TaxId")]
    public long PurchaseReturnDetailTaxId { get; set; }

    public long PurchaseReturnDetailId { get; set; }

    public long TaxId { get; set; }

    public double TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PurchaseReturnDetailId")]
    [InverseProperty("PurchaseReturnDetailTaxes")]
    public virtual PurchaseReturnDetail PurchaseReturnDetail { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("PurchaseReturnDetailTaxes")]
    public virtual Tax Tax { get; set; } = null!;
}
