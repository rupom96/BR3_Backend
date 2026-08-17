using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LPurchaseInDetail_Tax")]
public partial class LpurchaseInDetailTax
{
    [Key]
    [Column("LPurchaseInDetailTaxId")]
    public long LpurchaseInDetailTaxId { get; set; }

    [Column("LPurchaseInDetailId")]
    public Guid LpurchaseInDetailId { get; set; }

    public long TaxId { get; set; }

    public double TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("LpurchaseInDetailId")]
    [InverseProperty("LpurchaseInDetailTaxes")]
    public virtual LpurchaseInDetail LpurchaseInDetail { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("LpurchaseInDetailTaxes")]
    public virtual Tax Tax { get; set; } = null!;
}
