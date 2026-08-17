using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PPM_BenefitInvoiceRange")]
public partial class PpmBenefitInvoiceRange
{
    [Key]
    [Column("PPMBenefitInvoiceRangeId")]
    public long PpmbenefitInvoiceRangeId { get; set; }

    [Column("PPMBenefitId")]
    public long PpmbenefitId { get; set; }

    public double InvoiceLower { get; set; }

    public double InvoiceHigher { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AmtPer { get; set; } = null!;

    public double Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("PpmbenefitId")]
    [InverseProperty("PpmBenefitInvoiceRanges")]
    public virtual PpmBenefit Ppmbenefit { get; set; } = null!;
}
