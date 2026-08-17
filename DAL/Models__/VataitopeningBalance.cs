using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VATAITOpeningBalance")]
public partial class VataitopeningBalance
{
    [Key]
    [Column("VATAITOpeningBalanceId")]
    public long VataitopeningBalanceId { get; set; }

    public long BuyerId { get; set; }

    public double OpeningBalance { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime OpeningDate { get; set; }

    public long TaxId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("VataitopeningBalances")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("VataitopeningBalances")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("TaxId")]
    [InverseProperty("VataitopeningBalances")]
    public virtual Tax Tax { get; set; } = null!;
}
