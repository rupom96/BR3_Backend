using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VATTaxAdjustment")]
public partial class VattaxAdjustment
{
    [Key]
    [Column("VATTAXAdjustmentId")]
    public long VattaxadjustmentId { get; set; }

    public long AdjustmentId { get; set; }

    public long TaxId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string FinancialYear { get; set; } = null!;

    public double Amount { get; set; }

    public long CompanyId { get; set; }

    public long EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AdjustmentId")]
    [InverseProperty("VattaxAdjustments")]
    public virtual Adjustment Adjustment { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("VattaxAdjustments")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("VattaxAdjustments")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("VattaxAdjustments")]
    public virtual Tax Tax { get; set; } = null!;
}
