using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotation_Tax")]
[Index("CorpQuotationId", Name = "NonClusteredIndex-20150328-142722")]
public partial class CorpQuotationTax
{
    [Key]
    public long CorpQuotationTaxId { get; set; }

    public long CorpQuotationId { get; set; }

    public long TaxId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AmtPer { get; set; } = null!;

    public double Amount { get; set; }

    [ForeignKey("CorpQuotationId")]
    [InverseProperty("CorpQuotationTaxes")]
    public virtual CorpQuotation CorpQuotation { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("CorpQuotationTaxes")]
    public virtual Tax Tax { get; set; } = null!;
}
