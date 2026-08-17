using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotation_TaxRevision")]
public partial class CorpQuotationTaxRevision
{
    [Key]
    public long CorporateQuotationTaxRevisionId { get; set; }

    public long CorpQuotationRevisionId { get; set; }

    public long CorpQuotationId { get; set; }

    public long TaxId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string AmtPer { get; set; } = null!;

    public double Amount { get; set; }

    [ForeignKey("CorpQuotationRevisionId")]
    [InverseProperty("CorpQuotationTaxRevisions")]
    public virtual CorpQuotationRevision CorpQuotationRevision { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("CorpQuotationTaxRevisions")]
    public virtual Tax Tax { get; set; } = null!;
}
