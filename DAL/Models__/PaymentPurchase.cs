using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Payment_Purchase")]
public partial class PaymentPurchase
{
    [Key]
    public Guid PaymentPurchaseId { get; set; }

    public long PaymentId { get; set; }

    [Column("LPurchaseId")]
    public Guid LpurchaseId { get; set; }

    [Column("LPurchaseInNo")]
    [StringLength(35)]
    public string LpurchaseInNo { get; set; } = null!;

    public double PurchaseTotal { get; set; }

    public double PreviousDue { get; set; }

    public double PaidAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FullPaid { get; set; }

    public double CurrencyRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PaymentRequisitionNo { get; set; }
}
