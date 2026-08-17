using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesReturnDetail_Tax")]
public partial class SalesReturnDetailTax
{
    [Key]
    public long SalesReturnDetailTaxId { get; set; }

    public long SalesReturnDetailId { get; set; }

    public long TaxId { get; set; }

    public double TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? ChallanOrderDetailId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AmtPer { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? IsIncluded { get; set; }

    [ForeignKey("ChallanOrderDetailId")]
    [InverseProperty("SalesReturnDetailTaxes")]
    public virtual ChallanOrderDetail? ChallanOrderDetail { get; set; }

    [ForeignKey("SalesReturnDetailId")]
    [InverseProperty("SalesReturnDetailTaxes")]
    public virtual SalesReturnDetail SalesReturnDetail { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("SalesReturnDetailTaxes")]
    public virtual Tax Tax { get; set; } = null!;
}
