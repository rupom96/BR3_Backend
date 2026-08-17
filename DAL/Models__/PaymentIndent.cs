using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Payment_Indent")]
public partial class PaymentIndent
{
    [Key]
    public Guid PaymentIndentId { get; set; }

    public long PaymentId { get; set; }

    public long IndentId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string IndentNo { get; set; } = null!;

    public double IndentTotal { get; set; }

    public double PreviousDue { get; set; }

    public double PaidAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullPaid { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("IndentId")]
    [InverseProperty("PaymentIndents")]
    public virtual IndentDistributor Indent { get; set; } = null!;

    [ForeignKey("PaymentId")]
    [InverseProperty("PaymentIndents")]
    public virtual Payment Payment { get; set; } = null!;
}
