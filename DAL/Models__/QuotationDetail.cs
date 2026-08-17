using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("QuotationDetail")]
public partial class QuotationDetail
{
    [Key]
    public long QuotationDetailId { get; set; }

    public long QuotationId { get; set; }

    public long ProductId { get; set; }

    public double Quantity { get; set; }

    public double Price { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("QuotationDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("QuotationId")]
    [InverseProperty("QuotationDetails")]
    public virtual Quotation Quotation { get; set; } = null!;
}
