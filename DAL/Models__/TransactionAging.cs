using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("TransactionAging")]
public partial class TransactionAging
{
    [Key]
    public Guid TransactionAgingId { get; set; }

    /// <summary>
    /// Is the buyer has a combined ledger or not
    /// </summary>
    public bool? Combnined { get; set; }

    public long? BuyerId { get; set; }

    public long? SupplierId { get; set; }

    /// <summary>
    /// I=Invoice,O=OpeningBalance,A=Adjustment (+)ve
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? Type { get; set; }

    [StringLength(50)]
    public string? Number { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public double? Amount { get; set; }

    public double? DueAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastSettlementDate { get; set; }

    public bool? Settled { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("TransactionAgings")]
    public virtual Buyer? Buyer { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("TransactionAgings")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("TransactionAgings")]
    public virtual Supplier? Supplier { get; set; }

    [InverseProperty("TransactionAging")]
    public virtual ICollection<TransactionAgingDetail> TransactionAgingDetails { get; } = new List<TransactionAgingDetail>();
}
