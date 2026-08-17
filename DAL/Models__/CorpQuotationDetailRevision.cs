using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotationDetail_Revision")]
public partial class CorpQuotationDetailRevision
{
    [Key]
    public long CorpQuotationDetailRevisionId { get; set; }

    public long CorpQuotationDetailId { get; set; }

    public long ProductId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal Quantity { get; set; }

    public long UnitTypeId { get; set; }

    public double CurrencyRate { get; set; }

    public double Price { get; set; }

    [Column(TypeName = "text")]
    public string? AdditionalProductText { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("CorpQuotationDetailRevisions")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("CorpQuotationDetailRevisions")]
    public virtual UnitType UnitType { get; set; } = null!;
}
