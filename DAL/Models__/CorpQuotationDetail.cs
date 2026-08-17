using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CorpQuotationDetail")]
[Index("CorpQuotationId", Name = "NonClusteredIndex-20150328-142708")]
[Index("CorpQuotationId", "UnitTypeId", Name = "NonClusteredIndex-20150507-120250")]
public partial class CorpQuotationDetail
{
    [Key]
    public long CorpQuotationDetailId { get; set; }

    public long CorpQuotationId { get; set; }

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

    public byte[]? Image { get; set; }

    [ForeignKey("CorpQuotationId")]
    [InverseProperty("CorpQuotationDetails")]
    public virtual CorpQuotation CorpQuotation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("CorpQuotationDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UnitTypeId")]
    [InverseProperty("CorpQuotationDetails")]
    public virtual UnitType UnitType { get; set; } = null!;
}
