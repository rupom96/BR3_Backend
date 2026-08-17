using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("StockTransferDetail_Tax")]
public partial class StockTransferDetailTax
{
    [Key]
    public long StockTransferDetailTaxId { get; set; }

    public Guid StockTransferDetailId { get; set; }

    public long TaxId { get; set; }

    public double TaxAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("StockTransferDetailTaxes")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("StockTransferDetailId")]
    [InverseProperty("StockTransferDetailTaxes")]
    public virtual StockTransferDetail StockTransferDetail { get; set; } = null!;
}
