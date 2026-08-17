using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerOverDueInterestLogDetail")]
public partial class BuyerOverDueInterestLogDetail
{
    [Key]
    public Guid BuyerOverDueIntLogDetailId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string SettlementRefType { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string SettlementRefNo { get; set; } = null!;

    public double OverDays { get; set; }

    public double DueAmount { get; set; }

    public double ChargePercentage { get; set; }

    public double ChargeAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ProcessDate { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ChargeEffectionOn { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChargeEffectionRefNo { get; set; }

    public long CompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TransactionNo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? TransactionType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentPromiseDate { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerOverDueInterestLogDetails")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerOverDueInterestLogDetails")]
    public virtual Company Company { get; set; } = null!;
}
